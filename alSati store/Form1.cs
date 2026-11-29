using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace alSati_store
{
    public partial class MainForm : Form
    {
        private UserControl currentPage;
        private GameRepository gameRepository;
        private AppContext appContext;

        private List<Game> allGames = new List<Game>();
        private List<Game> featuredGames = new List<Game>();

        private System.Windows.Forms.Timer featuredTimer;
        private int currentFeaturedIndex;
        private int featuredImageRequestId;

        private WebClient featuredImageClient;
        private bool isClosing;

        private Bitmap featuredOriginalImage;
        private Bitmap featuredCoverImage;
        private Size featuredCoverSize = Size.Empty;

        // Modern Store Color Palette
        private readonly Color backgroundColor = Color.FromArgb(14, 10, 20);
        private readonly Color sidebarColor = Color.FromArgb(20, 14, 27);
        private readonly Color surfaceColor = Color.FromArgb(30, 22, 40);
        private readonly Color cardColor = Color.FromArgb(27, 20, 36);
        private readonly Color cardHoverColor = Color.FromArgb(38, 28, 52);
        private readonly Color cardBorderColor = Color.FromArgb(52, 39, 68);
        private readonly Color cardHoverBorderColor = Color.FromArgb(215, 72, 134);
        private readonly Color accentColor = Color.FromArgb(215, 72, 134);
        private readonly Color accentHoverColor = Color.FromArgb(235, 88, 150);
        private readonly Color freeBadgeBg = Color.FromArgb(24, 62, 52);
        private readonly Color freeBadgeFg = Color.FromArgb(86, 232, 168);

        private const int GameCardWidth = 340;
        private const int GameCardHeight = 385;
        private const int GameCoverWidth = 340;
        private const int GameCoverHeight = 240;
        private const int RecommendedLimit = 12;
        private const int ScrollAmount = 600;

        private Button btnLogout;
        private Button btnFeaturedPrimary;
        private Button btnFeaturedSecondary;
        private Button currentActiveNavButton;

        public int CurrentUserId { get; private set; }
        public string CurrentUsername { get; private set; }
        public string CurrentDisplayName { get; private set; }
        public string CurrentUserRole { get; private set; }

        private int featuredCategoryRequestId;
        private readonly Dictionary<int, List<string>> featuredCategoryCache
            = new Dictionary<int, List<string>>();
        private readonly Dictionary<Type, UserControl> cachedPages =
            new Dictionary<Type, UserControl>();

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(
            IntPtr hwnd,
            string pszSubAppName,
            string pszSubIdList);

        private void ApplyDarkScrollBar()
        {
            ApplyDarkThemeToScrollBar(pnlMain);
            ApplyDarkThemeToScrollBar(flpGames);
            ApplyDarkThemeToScrollBar(flpRecommended);
        }

        private void ApplyDarkThemeToScrollBar(Control control)
        {
            if (control == null || control.IsDisposed || !control.IsHandleCreated)
                return;

            SetWindowTheme(control.Handle, "DarkMode_Explorer", null);
        }

        public MainForm(
            int userId,
            string username,
            string displayName,
            string role,
            AppContext context)
        {
            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            EnableDoubleBuffer(pnlMain);
            EnableDoubleBuffer(pnlSidebar);
            EnableDoubleBuffer(pnlBrand);
            EnableDoubleBuffer(pnlFeatured);
            EnableDoubleBuffer(picFeaturedGame);
            EnableDoubleBuffer(pnlGameInfo);

            HiddenScrollFlowLayoutPanel.HideScrollBars(pnlMain);

            pnlMain.HandleCreated += (s, e) => SetWindowTheme(pnlMain.Handle, "DarkMode_Explorer", null);
            flpGames.HandleCreated += (s, e) => SetWindowTheme(flpGames.Handle, "DarkMode_Explorer", null);
            flpRecommended.HandleCreated += (s, e) => SetWindowTheme(flpRecommended.Handle, "DarkMode_Explorer", null);

            ApplyDarkScrollBar();

            appContext = context;
            CurrentUserId = userId;
            CurrentUsername = username;
            CurrentDisplayName = displayName;
            CurrentUserRole = role;

            gameRepository = new GameRepository();

            ApplyModernStyling();
            SetupBrandLogoGlow();
            SetupDynamicNavigationButtons();
            InitializeFeaturedCarousel();

            ConfigureHorizontalScrolling(flpGames);
            ConfigureHorizontalScrolling(flpRecommended);

            ConfigureArrowButton(btnDiscoverLeft, "btnDiscoverLeft", "‹");
            ConfigureArrowButton(btnDiscoverRight, "btnDiscoverRight", "›");
            ConfigureArrowButton(btnRecommendedLeft, "btnRecommendedLeft", "‹");
            ConfigureArrowButton(btnRecommendedRight, "btnRecommendedRight", "›");

            PositionArrowButtons();

            pnlDiscover.Resize += (s, e) =>
            {
                PositionArrowButtons();
                UpdateDiscoverArrows();
            };

            pnlRecommended.Resize += (s, e) =>
            {
                PositionArrowButtons();
                UpdateRecommendedArrows();
            };

            flpGames.Resize += (s, e) => UpdateDiscoverArrows();
            flpRecommended.Resize += (s, e) => UpdateRecommendedArrows();
            flpGames.Layout += (s, e) => UpdateDiscoverArrows();
            flpRecommended.Layout += (s, e) => UpdateRecommendedArrows();

            pnlFeatured.Resize += (s, e) =>
            {
                ApplyRoundedRegion(pnlFeatured, 18);
                PositionFeaturedControls();
            };

            picFeaturedGame.Resize += (s, e) =>
            {
                RenderFeaturedCover();
                PositionFeaturedControls();
            };

            pnlMain.Resize += (s, e) =>
            {
                PositionFeaturedControls();
                PositionArrowButtons();
                HiddenScrollFlowLayoutPanel.HideScrollBars(pnlMain);
            };

            pnlMain.Layout += (s, e) => HiddenScrollFlowLayoutPanel.HideScrollBars(pnlMain);

            btnDiscoverLeft.Click += (s, e) => ScrollGames(flpGames, -ScrollAmount);
            btnDiscoverRight.Click += (s, e) => ScrollGames(flpGames, ScrollAmount);
            btnRecommendedLeft.Click += (s, e) => ScrollGames(flpRecommended, -ScrollAmount);
            btnRecommendedRight.Click += (s, e) => ScrollGames(flpRecommended, ScrollAmount);

            SetupCarouselHover(pnlDiscover, flpGames, btnDiscoverLeft, btnDiscoverRight);
            SetupCarouselHover(pnlRecommended, flpRecommended, btnRecommendedLeft, btnRecommendedRight);

            lblUserName.Text = string.IsNullOrWhiteSpace(CurrentDisplayName) ? "Player" : CurrentDisplayName;

            CreateLogoutButton();
            pnlTopBar.Resize += (s, e) => PositionHeaderControls();
            this.Shown += (s, e) =>
            {
                PositionHeaderControls();
                ApplyRoundedRegionsInitial();
            };

            lblUserName.Visible = true;
            lblUserName.BringToFront();

            foreach (Control control in pnlTopBar.Controls)
                control.Visible = true;

            pnlTopBar.PerformLayout();
            SetActiveButton(btnHome);

            btnAddGame.Visible = string.Equals(CurrentUserRole, "ADMIN", StringComparison.OrdinalIgnoreCase);

            PositionFeaturedControls();
        }

        private static void EnableDoubleBuffer(Control ctrl)
        {
            if (ctrl == null) return;
            typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(ctrl, true, null);
        }

        private static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            if (bounds.Width <= 0 || bounds.Height <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }
            if (d > bounds.Width) d = bounds.Width;
            if (d > bounds.Height) d = bounds.Height;

            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void ApplyRoundedRegion(Control control, int radius)
        {
            if (control == null || control.IsDisposed || control.Width <= 0 || control.Height <= 0)
                return;

            using (GraphicsPath path = CreateRoundedPath(new Rectangle(0, 0, control.Width, control.Height), radius))
            {
                Region oldRegion = control.Region;
                control.Region = new Region(path);
                oldRegion?.Dispose();
            }
        }

        private void ApplyRoundedRegionsInitial()
        {
            ApplyRoundedRegion(pnlSearch, 12);
            ApplyRoundedRegion(pnlUser, 12);
            ApplyRoundedRegion(btnLogout, 12);
            ApplyRoundedRegion(pnlFeatured, 18);
            ApplyRoundedRegion(pnlTagRPG, 8);
            ApplyRoundedRegion(pnlTagAction, 8);
            ApplyRoundedRegion(pnlTagAdventure, 8);
            ApplyRoundedRegion(btnFeaturedPrimary, 10);
            ApplyRoundedRegion(btnFeaturedSecondary, 10);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplyDarkScrollBar();
        }

        private void ApplyModernStyling()
        {
            BackColor = backgroundColor;
            pnlMain.BackColor = backgroundColor;
            pnlSidebar.BackColor = sidebarColor;
            picFeaturedGame.BackColor = Color.FromArgb(24, 17, 33);

            pnlSearch.BackColor = surfaceColor;
            txtSearch.BackColor = surfaceColor;
            pnlUser.BackColor = surfaceColor;

            pnlSearch.Paint += (s, e) => DrawRoundedBorder(e.Graphics, pnlSearch.ClientRectangle, 12, Color.FromArgb(55, 42, 72));
            pnlUser.Paint += (s, e) => DrawRoundedBorder(e.Graphics, pnlUser.ClientRectangle, 12, Color.FromArgb(55, 42, 72));

            pnlSidebar.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Color.FromArgb(36, 26, 48), 1))
                {
                    e.Graphics.DrawLine(pen, pnlSidebar.Width - 1, 0, pnlSidebar.Width - 1, pnlSidebar.Height);
                }
            };

            picFeaturedGame.Paint -= PicFeaturedGame_Paint;
            picFeaturedGame.Paint += PicFeaturedGame_Paint;
        }

        // Glowing Gamepad Logo in pnlBrand
        private void SetupBrandLogoGlow()
        {
            lblBrandIcon.Visible = false;
            pnlBrand.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                int boxSize = 68;
                int boxX = (pnlBrand.Width - boxSize) / 2;
                int boxY = 16;
                Rectangle iconBox = new Rectangle(boxX, boxY, boxSize, boxSize);

                // Multi-layered ambient pink/purple neon glow behind the logo badge
                for (int i = 18; i >= 2; i -= 3)
                {
                    int alpha = Math.Max(4, 34 - i);
                    Rectangle glowRect = new Rectangle(
                        iconBox.X - i / 2,
                        iconBox.Y - i / 2,
                        iconBox.Width + i,
                        iconBox.Height + i);
                    using (GraphicsPath glowPath = CreateRoundedPath(glowRect, 18 + i / 3))
                    using (SolidBrush glowBrush = new SolidBrush(Color.FromArgb(alpha, 235, 85, 155)))
                    {
                        g.FillPath(glowBrush, glowPath);
                    }
                }

                // Gradient icon container
                using (GraphicsPath boxPath = CreateRoundedPath(iconBox, 18))
                {
                    using (var fillBrush = new LinearGradientBrush(
                        iconBox,
                        Color.FromArgb(78, 34, 72),
                        Color.FromArgb(42, 22, 54),
                        LinearGradientMode.ForwardDiagonal))
                    {
                        g.FillPath(fillBrush, boxPath);
                    }

                    using (Pen rimPen = new Pen(Color.FromArgb(190, 245, 110, 170), 1.5f))
                    {
                        g.DrawPath(rimPen, boxPath);
                    }
                }

                // Crisp Vector Gamepad Icon with subtle glow
                DrawGamepadVector(g, iconBox);
            };
        }

        private static void DrawGamepadVector(Graphics g, Rectangle bounds)
        {
            float cx = bounds.X + bounds.Width / 2f;
            float cy = bounds.Y + bounds.Height / 2f + 1f;

            using (GraphicsPath pad = new GraphicsPath())
            {
                // Sleek modern controller silhouette
                pad.AddArc(cx - 21, cy - 11, 16, 16, 130, 140);
                pad.AddLine(cx - 10, cy - 11, cx + 10, cy - 11);
                pad.AddArc(cx + 5, cy - 11, 16, 16, 270, 140);
                pad.AddLine(cx + 19, cy + 8, cx + 12, cy + 13);
                pad.AddLine(cx + 12, cy + 13, cx + 6, cy + 5);
                pad.AddLine(cx + 6, cy + 5, cx - 6, cy + 5);
                pad.AddLine(cx - 6, cy + 5, cx - 12, cy + 13);
                pad.AddLine(cx - 12, cy + 13, cx - 19, cy + 8);
                pad.CloseFigure();

                // Soft inner glow halo around controller
                using (Pen glowPen = new Pen(Color.FromArgb(95, 255, 130, 190), 4.5f) { LineJoin = LineJoin.Round })
                {
                    g.DrawPath(glowPen, pad);
                }

                using (var bodyBrush = new LinearGradientBrush(
                    new RectangleF(cx - 22, cy - 12, 44, 26),
                    Color.FromArgb(255, 135, 190),
                    Color.FromArgb(225, 72, 138),
                    LinearGradientMode.Vertical))
                {
                    g.FillPath(bodyBrush, pad);
                }

                // D-Pad (Left)
                using (Pen dpadPen = new Pen(Color.FromArgb(45, 20, 48), 2.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    g.DrawLine(dpadPen, cx - 12, cy - 3, cx - 6, cy - 3);
                    g.DrawLine(dpadPen, cx - 9, cy - 6, cx - 9, cy);
                }

                // Action Buttons (Right)
                using (SolidBrush btnBrush = new SolidBrush(Color.FromArgb(255, 235, 245)))
                {
                    g.FillEllipse(btnBrush, cx + 8.5f, cy - 6.5f, 3.2f, 3.2f);
                    g.FillEllipse(btnBrush, cx + 8.5f, cy - 0.5f, 3.2f, 3.2f);
                    g.FillEllipse(btnBrush, cx + 5.5f, cy - 3.5f, 3.2f, 3.2f);
                    g.FillEllipse(btnBrush, cx + 11.5f, cy - 3.5f, 3.2f, 3.2f);
                }
            }
        }

        // Smooth Dynamic Hover & Active Pill Indicator for Sidebar Navigation
        private void SetupDynamicNavigationButtons()
        {
            Button[] navButtons = { btnHome, btnWishlist, btnLibrary, btnStore, btnAddGame };

            foreach (Button btn in navButtons)
            {
                if (btn == null) continue;
                EnableDoubleBuffer(btn);

                float hoverProgress = 0f;
                bool isHovering = false;

                System.Windows.Forms.Timer animTimer = new System.Windows.Forms.Timer { Interval = 15 };
                animTimer.Tick += (s, e) =>
                {
                    float target = isHovering ? 1f : 0f;
                    if (Math.Abs(hoverProgress - target) < 0.08f)
                    {
                        hoverProgress = target;
                        animTimer.Stop();
                    }
                    else
                    {
                        hoverProgress += (target - hoverProgress) * 0.28f;
                    }
                    btn.Invalidate();
                };

                btn.MouseEnter += (s, e) =>
                {
                    isHovering = true;
                    animTimer.Start();
                };

                btn.MouseLeave += (s, e) =>
                {
                    isHovering = false;
                    animTimer.Start();
                };

                btn.Disposed += (s, e) => animTimer.Dispose();

                btn.Paint += (s, e) =>
                {
                    Graphics g = e.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(sidebarColor);

                    bool isActive = (btn == currentActiveNavButton);
                    Rectangle pillRect = new Rectangle(12, 5, btn.Width - 24, btn.Height - 10);

                    if (isActive)
                    {
                        using (GraphicsPath path = CreateRoundedPath(pillRect, 11))
                        {
                            using (var brush = new LinearGradientBrush(
                                pillRect,
                                Color.FromArgb(222, 74, 138),
                                Color.FromArgb(172, 52, 112),
                                LinearGradientMode.Horizontal))
                            {
                                g.FillPath(brush, path);
                            }
                        }

                        // Glowing left accent indicator bar
                        Rectangle barRect = new Rectangle(3, 13, 4, btn.Height - 26);
                        using (GraphicsPath barPath = CreateRoundedPath(barRect, 2))
                        using (SolidBrush barBrush = new SolidBrush(Color.FromArgb(255, 165, 205)))
                        {
                            g.FillPath(barBrush, barPath);
                        }
                    }
                    else if (hoverProgress > 0.01f)
                    {
                        int bgAlpha = (int)(hoverProgress * 255);
                        Color hoverFill = Color.FromArgb(
                            bgAlpha,
                            44, 31, 60);

                        using (GraphicsPath path = CreateRoundedPath(pillRect, 11))
                        {
                            using (SolidBrush brush = new SolidBrush(hoverFill))
                            {
                                g.FillPath(brush, path);
                            }
                            using (Pen borderPen = new Pen(Color.FromArgb((int)(hoverProgress * 120), 215, 72, 134), 1f))
                            {
                                g.DrawPath(borderPen, path);
                            }
                        }

                        // Dynamic expanding left indicator on hover
                        int barH = (int)((btn.Height - 28) * hoverProgress);
                        if (barH > 2)
                        {
                            int barY = (btn.Height - barH) / 2;
                            Rectangle barRect = new Rectangle(4, barY, 3, barH);
                            using (GraphicsPath barPath = CreateRoundedPath(barRect, 2))
                            using (SolidBrush barBrush = new SolidBrush(Color.FromArgb((int)(hoverProgress * 220), 215, 72, 134)))
                            {
                                g.FillPath(barBrush, barPath);
                            }
                        }
                    }

                    // Smooth text shift on hover (slides 5px right smoothly)
                    int textOffsetX = 24 + (isActive ? 3 : (int)Math.Round(hoverProgress * 6f));
                    Color textColor = isActive
                        ? Color.White
                        : BlendColors(Color.FromArgb(185, 178, 205), Color.White, hoverProgress);

                    Rectangle textRect = new Rectangle(textOffsetX, 0, btn.Width - textOffsetX - 10, btn.Height);
                    TextRenderer.DrawText(
                        g,
                        btn.Text,
                        btn.Font,
                        textRect,
                        textColor,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPrefix);
                };
            }
        }

        private static Color BlendColors(Color c1, Color c2, float amount)
        {
            amount = Math.Max(0f, Math.Min(1f, amount));
            int r = (int)(c1.R + (c2.R - c1.R) * amount);
            int g = (int)(c1.G + (c2.G - c1.G) * amount);
            int b = (int)(c1.B + (c2.B - c1.B) * amount);
            return Color.FromArgb(r, g, b);
        }

        private static void DrawRoundedBorder(Graphics g, Rectangle rect, int radius, Color borderColor, float width = 1.2f)
        {
            if (rect.Width <= 2 || rect.Height <= 2) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle inner = new Rectangle(rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
            using (GraphicsPath path = CreateRoundedPath(inner, radius))
            using (Pen pen = new Pen(borderColor, width))
            {
                g.DrawPath(pen, path);
            }
        }

        private void PicFeaturedGame_Paint(object sender, PaintEventArgs e)
        {
            PictureBox pic = sender as PictureBox;
            if (pic == null || pic.Width <= 0 || pic.Height <= 0)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int leftFadeWidth = Math.Min(pic.Width, (int)(pic.Width * 0.68));
            if (leftFadeWidth > 0)
            {
                Rectangle leftRect = new Rectangle(0, 0, leftFadeWidth, pic.Height);
                using (var leftBrush = new LinearGradientBrush(
                    leftRect,
                    Color.FromArgb(235, 14, 10, 20),
                    Color.FromArgb(0, 14, 10, 20),
                    LinearGradientMode.Horizontal))
                {
                    e.Graphics.FillRectangle(leftBrush, leftRect);
                }
            }

            int bottomFadeHeight = Math.Min(pic.Height, 175);
            Rectangle bottomRect = new Rectangle(0, pic.Height - bottomFadeHeight, pic.Width, bottomFadeHeight);
            using (var bottomBrush = new LinearGradientBrush(
                bottomRect,
                Color.FromArgb(0, 14, 10, 20),
                Color.FromArgb(242, 14, 10, 20),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(bottomBrush, bottomRect);
            }

            DrawRoundedBorder(e.Graphics, pic.ClientRectangle, 18, Color.FromArgb(62, 46, 82), 1.5f);
        }


        private async void MainForm_Load(object sender, EventArgs e)
        {
            await LoadHomeDataAsync();
        }

        private async Task LoadHomeDataAsync()
        {
            if (isClosing || gameRepository == null)
                return;

            try
            {
                // تنفيذ استعلامات Oracle خارج خيط الواجهة.
                var homeData = await Task.Run(() =>
                {
                    List<Game> games =
                        gameRepository.GetAllGames() ?? new List<Game>();

                    List<Game> latest =
                        gameRepository.GetLatestGames(20) ?? new List<Game>();

                    List<Game> topRated =
                        gameRepository.GetTopRatedGames(10) ?? new List<Game>();

                    List<Game> bestSelling =
                        gameRepository.GetBestSellingGames(10) ?? new List<Game>();

                    return new
                    {
                        AllGames = games,
                        LatestGames = latest,
                        TopRatedGames = topRated,
                        BestSellingGames = bestSelling
                    };
                });

                if (isClosing || IsDisposed || !IsHandleCreated)
                    return;

                allGames = homeData.AllGames;

                featuredGames = new List<Game>();
                for (int i = 0; i < homeData.LatestGames.Count && i < 4; i++)
                {
                    if (homeData.LatestGames[i] != null)
                        featuredGames.Add(homeData.LatestGames[i]);
                }

                // دمج الأعلى تقييمًا والأكثر مبيعًا دون تكرار الألعاب.
                HashSet<int> addedGameIds = new HashSet<int>();
                List<Game> finalRecommended = new List<Game>();

                foreach (Game game in homeData.TopRatedGames)
                {
                    if (game == null)
                        continue;

                    if (addedGameIds.Add(game.GameId))
                        finalRecommended.Add(game);

                    if (finalRecommended.Count >= RecommendedLimit)
                        break;
                }

                foreach (Game game in homeData.BestSellingGames)
                {
                    if (finalRecommended.Count >= RecommendedLimit)
                        break;

                    if (game != null && addedGameIds.Add(game.GameId))
                        finalRecommended.Add(game);
                }

                PopulateGameCarousel(flpGames, allGames);
                PopulateGameCarousel(flpRecommended, finalRecommended);

                StartFeaturedCarousel();
            }
            catch (Exception ex)
            {
                if (!isClosing && !IsDisposed)
                {
                    MessageBox.Show(
                        "حدث خطأ أثناء تحميل الصفحة الرئيسية:\n" + ex.Message,
                        "Home Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }


        private void InitializeFeaturedCarousel()
        {
            picFeaturedGame.SizeMode = PictureBoxSizeMode.StretchImage;
            picFeaturedGame.BackColor = Color.FromArgb(24, 17, 33);
            pnlFeatured.BackColor = backgroundColor;

            Control[] overlayControls =
            {
                lblGameTitle,
                lblGameRating,
                lblGamePrice,
                pnlTagRPG,
                pnlTagAction,
                pnlTagAdventure,
                pnlSlideIndicators
            };

            foreach (Control ctrl in overlayControls)
            {
                if (ctrl.Parent != picFeaturedGame)
                {
                    ctrl.Parent?.Controls.Remove(ctrl);
                    picFeaturedGame.Controls.Add(ctrl);
                }
                ctrl.BackColor = Color.Transparent;
            }

            pnlGameInfo.Visible = false;

            btnFeaturedPrimary = new Button
            {
                Name = "btnFeaturedPrimary",
                Text = "▶   View Game",
                Size = new Size(165, 42),
                BackColor = accentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };
            btnFeaturedPrimary.FlatAppearance.BorderSize = 0;
            btnFeaturedPrimary.FlatAppearance.MouseOverBackColor = accentHoverColor;
            btnFeaturedPrimary.Click += (s, e) =>
            {
                if (featuredGames != null && currentFeaturedIndex >= 0 && currentFeaturedIndex < featuredGames.Count)
                    OpenGameDetails(featuredGames[currentFeaturedIndex], true);
            };
            picFeaturedGame.Controls.Add(btnFeaturedPrimary);

            btnFeaturedSecondary = new Button
            {
                Name = "btnFeaturedSecondary",
                Text = "▦   Browse Store",
                Size = new Size(155, 42),
                BackColor = Color.FromArgb(42, 31, 56),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };
            btnFeaturedSecondary.FlatAppearance.BorderSize = 0;
            btnFeaturedSecondary.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 46, 82);
            btnFeaturedSecondary.Click += btnStore_Click;
            picFeaturedGame.Controls.Add(btnFeaturedSecondary);

            lblGamePrice.BackColor = Color.FromArgb(35, 25, 48);
            lblGamePrice.TextAlign = ContentAlignment.MiddleCenter;
            lblGamePrice.Font = new Font("Segoe UI", 15F, FontStyle.Bold);

            pnlSlideIndicators.Anchor = AnchorStyles.Bottom;

            featuredTimer = new System.Windows.Forms.Timer { Interval = 4500 };
            featuredTimer.Tick += (s, e) =>
            {
                if (isClosing || currentPage != null || !pnlFeatured.Visible)
                    return;
                ShowNextFeaturedGame();
            };

            PositionFeaturedControls();
        }

        private void PositionFeaturedControls()
        {
            if (picFeaturedGame == null || pnlSlideIndicators == null)
                return;

            int width = picFeaturedGame.ClientSize.Width;
            int height = picFeaturedGame.ClientSize.Height;
            if (width <= 0 || height <= 0)
                return;

            int leftMargin = 34;

            lblGameTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblGameTitle.Location = new Point(leftMargin, height - 220);
            lblGameTitle.Size = new Size(Math.Max(260, width - 300), 52);

            lblGameRating.Location = new Point(leftMargin + 2, height - 164);
            lblGameRating.Size = new Size(280, 26);

            LayoutFeaturedTags(leftMargin + 2, height - 130);

            if (btnFeaturedPrimary != null && btnFeaturedSecondary != null)
            {
                btnFeaturedPrimary.Location = new Point(leftMargin + 2, height - 84);
                btnFeaturedSecondary.Location = new Point(btnFeaturedPrimary.Right + 12, height - 84);
                ApplyRoundedRegion(btnFeaturedPrimary, 10);
                ApplyRoundedRegion(btnFeaturedSecondary, 10);
                btnFeaturedPrimary.BringToFront();
                btnFeaturedSecondary.BringToFront();
            }

            int priceWidth = 140;
            int priceHeight = 42;
            lblGamePrice.Size = new Size(priceWidth, priceHeight);
            lblGamePrice.Location = new Point(Math.Max(leftMargin, width - priceWidth - 34), height - 84);
            ApplyRoundedRegion(lblGamePrice, 10);

            int indicatorWidth = pnlSlideIndicators.Width;
            pnlSlideIndicators.Location = new Point(
                Math.Max(0, (width - indicatorWidth) / 2),
                Math.Max(0, height - pnlSlideIndicators.Height - 12));

            pnlSlideIndicators.BringToFront();
            lblGameTitle.BringToFront();
            lblGameRating.BringToFront();
            lblGamePrice.BringToFront();
        }

        private void LayoutFeaturedTags(int startX, int y)
        {
            Panel[] tagPanels = { pnlTagRPG, pnlTagAction, pnlTagAdventure };
            Label[] tagLabels = { lblTagRPG, lblTagAction, lblTagAdventure };

            int x = startX;
            int gap = 8;

            for (int i = 0; i < tagPanels.Length; i++)
            {
                if (!tagPanels[i].Visible)
                    continue;

                Size textSize = TextRenderer.MeasureText(tagLabels[i].Text, tagLabels[i].Font);
                int panelWidth = Math.Max(62, textSize.Width + 20);
                tagPanels[i].Size = new Size(panelWidth, 26);
                tagPanels[i].Location = new Point(x, y);
                ApplyRoundedRegion(tagPanels[i], 8);
                tagPanels[i].BringToFront();
                x += panelWidth + gap;
            }
        }

        private void StartFeaturedCarousel()
        {
            featuredTimer?.Stop();

            if (featuredGames == null || featuredGames.Count == 0)
            {
                ClearFeaturedGame();
                UpdateFeaturedIndicators();
                return;
            }

            currentFeaturedIndex = 0;
            ShowFeaturedGameAt(currentFeaturedIndex);

            if (featuredGames.Count > 1 && currentPage == null && pnlFeatured.Visible)
                featuredTimer.Start();
        }

        private void ShowNextFeaturedGame()
        {
            if (isClosing || currentPage != null || !pnlFeatured.Visible ||
                featuredGames == null || featuredGames.Count <= 1)
                return;

            currentFeaturedIndex = (currentFeaturedIndex + 1) % featuredGames.Count;
            ShowFeaturedGameAt(currentFeaturedIndex);
        }

        private void ShowFeaturedGameAt(int index)
        {
            if (isClosing || currentPage != null || !pnlFeatured.Visible ||
                featuredGames == null || index < 0 || index >= featuredGames.Count)
                return;

            currentFeaturedIndex = index;
            LoadFeaturedGame(featuredGames[index]);
            UpdateFeaturedIndicators();
        }

        private void UpdateFeaturedIndicators()
        {
            Label[] indicators = { lblIndicator1, lblIndicator2, lblIndicator3, lblIndicator4 };

            for (int i = 0; i < indicators.Length; i++)
            {
                bool active = i == currentFeaturedIndex && i < featuredGames.Count;
                indicators[i].BackColor = active ? accentColor : Color.FromArgb(140, 135, 160);
                indicators[i].Size = active ? new Size(32, 7) : new Size(10, 7);
                indicators[i].Visible = i < featuredGames.Count;
                indicators[i].Cursor = Cursors.Hand;
                ApplyRoundedRegion(indicators[i], 4);

                indicators[i].Click -= FeaturedIndicator_Click;
                indicators[i].Click += FeaturedIndicator_Click;
            }

            int x = 5;
            for (int i = 0; i < indicators.Length; i++)
            {
                if (!indicators[i].Visible) continue;
                indicators[i].Location = new Point(x, 6);
                x += indicators[i].Width + 10;
            }

            int totalWidth = x > 5 ? x - 10 : 0;
            pnlSlideIndicators.Width = Math.Max(0, totalWidth + 10);
            PositionFeaturedControls();
        }

        private void FeaturedIndicator_Click(object sender, EventArgs e)
        {
            Label[] indicators = { lblIndicator1, lblIndicator2, lblIndicator3, lblIndicator4 };
            for (int i = 0; i < indicators.Length; i++)
            {
                if (sender == indicators[i] && i < featuredGames.Count)
                {
                    ShowFeaturedGameAt(i);
                    break;
                }
            }
        }


        private async void LoadFeaturedGame(Game game)
        {
            if (game == null)
            {
                ClearFeaturedGame();
                return;
            }

            int requestId = ++featuredCategoryRequestId;

            lblGameTitle.Text = game.GameName ?? "Unknown Game";

            bool isFree = game.Price == 0;

            lblGamePrice.Text = isFree
                ? "FREE TO PLAY"
                : "$" + game.Price.ToString("0.00");

            lblGamePrice.ForeColor = isFree ? freeBadgeFg : Color.White;
            lblGamePrice.BackColor = isFree
                ? freeBadgeBg
                : Color.FromArgb(40, 29, 54);

            lblGamePrice.Font = new Font(
                "Segoe UI",
                isFree ? 11F : 15F,
                FontStyle.Bold);

            lblGameRating.Text = game.RatingCount > 0
                ? "★  " + game.AverageRating.ToString("0.0")
                    + " / 5   (" + game.RatingCount + " reviews)"
                : "★  New Release";

            LoadFeaturedBackground(game.CoverImage);

            // إخفاء التصنيفات القديمة أثناء تحميل تصنيفات اللعبة الجديدة.
            pnlTagRPG.Visible = false;
            pnlTagAction.Visible = false;
            pnlTagAdventure.Visible = false;

            PositionFeaturedControls();

            try
            {
                List<string> categories;

                if (featuredCategoryCache.TryGetValue(game.GameId, out var cached))
                {
                    categories = cached;
                }
                else
                {
                    categories = await Task.Run(() =>
                        gameRepository.GetGameCategories(game.GameId)
                        ?? new List<string>());

                    if (isClosing || IsDisposed)
                        return;

                    // لا نعرض نتيجة طلب قديم.
                    if (requestId != featuredCategoryRequestId)
                        return;

                    featuredCategoryCache[game.GameId] = categories;
                }

                if (isClosing || IsDisposed ||
                    requestId != featuredCategoryRequestId)
                    return;

                Panel[] tagPanels =
                {
            pnlTagRPG,
            pnlTagAction,
            pnlTagAdventure
        };

                Label[] tagLabels =
                {
            lblTagRPG,
            lblTagAction,
            lblTagAdventure
        };

                for (int i = 0; i < tagPanels.Length; i++)
                {
                    bool hasCategory =
                        categories != null && i < categories.Count;

                    tagPanels[i].Visible = hasCategory;

                    if (hasCategory)
                        tagLabels[i].Text = categories[i];
                }

                PositionFeaturedControls();
            }
            catch
            {
                if (requestId == featuredCategoryRequestId)
                {
                    pnlTagRPG.Visible = false;
                    pnlTagAction.Visible = false;
                    pnlTagAdventure.Visible = false;
                }
            }
        }


        private void LoadFeaturedBackground(string imagePath)
        {
            featuredImageRequestId++;
            int requestId = featuredImageRequestId;
            CancelFeaturedImageRequest();
            ClearFeaturedImage();

            if (string.IsNullOrWhiteSpace(imagePath))
                return;

            try
            {
                if (Uri.TryCreate(imagePath, UriKind.Absolute, out Uri imageUri) &&
                    (imageUri.Scheme == Uri.UriSchemeHttp || imageUri.Scheme == Uri.UriSchemeHttps))
                {
                    WebClient client = new WebClient();
                    featuredImageClient = client;

                    client.DownloadDataCompleted += (sender, e) =>
                    {
                        WebClient completedClient = sender as WebClient;
                        if (completedClient != null)
                        {
                            if (featuredImageClient == completedClient)
                                featuredImageClient = null;
                            completedClient.Dispose();
                        }

                        if (isClosing || requestId != featuredImageRequestId ||
                            e.Cancelled || e.Error != null || e.Result == null)
                            return;

                        try
                        {
                            using (MemoryStream stream = new MemoryStream(e.Result))
                            using (Image downloaded = Image.FromStream(stream))
                            {
                                Bitmap image = new Bitmap(downloaded);
                                if (requestId != featuredImageRequestId || isClosing)
                                {
                                    image.Dispose();
                                    return;
                                }
                                SetFeaturedImage(image);
                            }
                        }
                        catch
                        {
                            if (requestId == featuredImageRequestId)
                                ClearFeaturedImage();
                        }
                    };

                    client.DownloadDataAsync(imageUri, requestId);
                    return;
                }

                string fullPath = Path.IsPathRooted(imagePath)
                    ? imagePath
                    : Path.Combine(Application.StartupPath, imagePath);

                if (!File.Exists(fullPath))
                    return;

                using (Image original = Image.FromFile(fullPath))
                {
                    SetFeaturedImage(new Bitmap(original));
                }
            }
            catch
            {
                if (requestId == featuredImageRequestId)
                    ClearFeaturedImage();
            }
        }

        private void SetFeaturedImage(Bitmap image)
        {
            if (image == null) return;
            if (isClosing) { image.Dispose(); return; }

            DisposeFeaturedImages();
            featuredOriginalImage = image;
            RenderFeaturedCover();
        }

        private void RenderFeaturedCover()
        {
            if (picFeaturedGame == null || featuredOriginalImage == null || isClosing)
                return;

            int targetWidth = picFeaturedGame.ClientSize.Width;
            int targetHeight = picFeaturedGame.ClientSize.Height;
            if (targetWidth <= 0 || targetHeight <= 0)
                return;

            Size targetSize = new Size(targetWidth, targetHeight);
            if (featuredCoverImage != null && featuredCoverSize == targetSize)
                return;

            Bitmap newCover = null;
            try
            {
                newCover = CreateCoverImage(featuredOriginalImage, targetWidth, targetHeight);
                Image oldImage = picFeaturedGame.Image;

                picFeaturedGame.Image = newCover;
                picFeaturedGame.SizeMode = PictureBoxSizeMode.StretchImage;

                featuredCoverImage = newCover;
                featuredCoverSize = targetSize;
                newCover = null;

                if (oldImage != null && oldImage != featuredOriginalImage && oldImage != featuredCoverImage)
                    oldImage.Dispose();

                picFeaturedGame.Invalidate();
            }
            catch
            {
                newCover?.Dispose();
            }
        }

        private Bitmap CreateCoverImage(Image source, int targetWidth, int targetHeight)
        {
            if (source == null || targetWidth <= 0 || targetHeight <= 0)
                return null;

            Bitmap result = new Bitmap(targetWidth, targetHeight);
            float sourceRatio = (float)source.Width / source.Height;
            float targetRatio = (float)targetWidth / targetHeight;

            Rectangle sourceRectangle;
            if (sourceRatio > targetRatio)
            {
                int cropWidth = (int)(source.Height * targetRatio);
                int cropX = (source.Width - cropWidth) / 2;
                sourceRectangle = new Rectangle(cropX, 0, cropWidth, source.Height);
            }
            else
            {
                int cropHeight = (int)(source.Width / targetRatio);
                int cropY = (source.Height - cropHeight) / 2;
                sourceRectangle = new Rectangle(0, cropY, source.Width, cropHeight);
            }

            using (Graphics graphics = Graphics.FromImage(result))
            {
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                graphics.CompositingQuality = CompositingQuality.HighQuality;

                graphics.DrawImage(
                    source,
                    new Rectangle(0, 0, targetWidth, targetHeight),
                    sourceRectangle,
                    GraphicsUnit.Pixel);
            }

            return result;
        }

        private void DisposeFeaturedImages()
        {
            Image oldPictureImage = picFeaturedGame.Image;
            picFeaturedGame.Image = null;

            if (oldPictureImage != null && oldPictureImage != featuredOriginalImage && oldPictureImage != featuredCoverImage)
            {
                try { oldPictureImage.Dispose(); } catch { }
            }

            featuredCoverImage?.Dispose();
            featuredCoverImage = null;

            featuredOriginalImage?.Dispose();
            featuredOriginalImage = null;

            featuredCoverSize = Size.Empty;
        }

        private void ClearFeaturedImage()
        {
            DisposeFeaturedImages();
            picFeaturedGame.Invalidate();
        }

        private void CancelFeaturedImageRequest()
        {
            if (featuredImageClient == null) return;
            WebClient client = featuredImageClient;
            featuredImageClient = null;
            try { client.CancelAsync(); } catch { }
        }

        private void ClearFeaturedGame()
        {
            featuredImageRequestId++;
            CancelFeaturedImageRequest();
            ClearFeaturedImage();

            lblGameTitle.Text = "No games available";
            lblGameRating.Text = "";
            lblGamePrice.Text = "";

            pnlTagRPG.Visible = false;
            pnlTagAction.Visible = false;
            pnlTagAdventure.Visible = false;

            UpdateFeaturedIndicators();
        }

        private void PopulateGameCarousel(FlowLayoutPanel flowPanel, List<Game> games)
        {
            if (flowPanel == null) return;

            foreach (Control control in flowPanel.Controls)
            {
                DisposeControlImages(control);
                control.Dispose();
            }

            flowPanel.Controls.Clear();
            ConfigureHorizontalScrolling(flowPanel);

            if (games == null)
            {
                UpdateArrowsForFlow(flowPanel);
                return;
            }

            foreach (Game game in games)
            {
                if (game == null) continue;

                Panel card = CreateGameCard(game);
                flowPanel.Controls.Add(card);

                Panel carouselPanel = flowPanel == flpGames ? pnlDiscover : pnlRecommended;
                Button leftButton = flowPanel == flpGames ? btnDiscoverLeft : btnRecommendedLeft;
                Button rightButton = flowPanel == flpGames ? btnDiscoverRight : btnRecommendedRight;

                AttachCardHoverEvents(card, carouselPanel, flowPanel, leftButton, rightButton);
            }

            flowPanel.AutoScrollPosition = new Point(0, 0);
            flowPanel.PerformLayout();
            UpdateArrowsForFlow(flowPanel);
        }

        private Panel CreateGameCard(Game game)
        {
            float hoverProgress = 0f;
            bool isHovered = false;
            bool isFree = game.Price == 0;

            Panel card = new Panel
            {
                Size = new Size(GameCardWidth, GameCardHeight),
                BackColor = cardColor,
                Margin = new Padding(0, 6, 16, 6),
                Cursor = Cursors.Hand
            };
            EnableDoubleBuffer(card);
            ApplyRoundedRegion(card, 14);

            PictureBox cover = new PictureBox
            {
                Location = new Point(0, 0),
                Size = new Size(GameCoverWidth, GameCoverHeight),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.FromArgb(22, 16, 30),
                Cursor = Cursors.Hand
            };
            EnableDoubleBuffer(cover);

            System.Windows.Forms.Timer cardAnimTimer = new System.Windows.Forms.Timer { Interval = 16 };
            cardAnimTimer.Tick += (s, e) =>
            {
                float target = isHovered ? 1f : 0f;
                if (Math.Abs(hoverProgress - target) < 0.08f)
                {
                    hoverProgress = target;
                    cardAnimTimer.Stop();
                }
                else
                {
                    hoverProgress += (target - hoverProgress) * 0.28f;
                }

                card.BackColor = BlendColors(cardColor, cardHoverColor, hoverProgress);
                card.Invalidate();
                cover.Invalidate();
            };
            card.Disposed += (s, e) => cardAnimTimer.Dispose();

            // Full-card rounded border + full-card ambient pink hover highlight
            card.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                if (hoverProgress > 0.01f)
                {
                    // Full-card soft top-to-bottom pink sheen
                    using (var sheenBrush = new LinearGradientBrush(
                        card.ClientRectangle,
                        Color.FromArgb((int)(hoverProgress * 36), 215, 72, 134),
                        Color.FromArgb((int)(hoverProgress * 12), 215, 72, 134),
                        LinearGradientMode.Vertical))
                    {
                        g.FillRectangle(sheenBrush, card.ClientRectangle);
                    }
                }

                Color borderColor = BlendColors(cardBorderColor, cardHoverBorderColor, hoverProgress);
                float borderWidth = 1.1f + hoverProgress * 0.9f;
                DrawRoundedBorder(g, card.ClientRectangle, 14, borderColor, borderWidth);
            };

            // Cover art bottom fade + full-card top/side border & subtle hover illumination
            cover.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Color currentCardBg = BlendColors(cardColor, cardHoverColor, hoverProgress);
                int fadeH = 44;
                Rectangle fadeRect = new Rectangle(0, cover.Height - fadeH, cover.Width, fadeH);
                using (var brush = new LinearGradientBrush(
                    fadeRect,
                    Color.FromArgb(0, currentCardBg.R, currentCardBg.G, currentCardBg.B),
                    Color.FromArgb(225, currentCardBg.R, currentCardBg.G, currentCardBg.B),
                    LinearGradientMode.Vertical))
                {
                    g.FillRectangle(brush, fadeRect);
                }

                if (hoverProgress > 0.01f)
                {
                    // Subtle full-cover luminous pink tint so hover wraps the entire card uniformly
                    using (SolidBrush tintBrush = new SolidBrush(Color.FromArgb((int)(hoverProgress * 26), 215, 72, 134)))
                    {
                        g.FillRectangle(tintBrush, cover.ClientRectangle);
                    }

                    // Draw top & side rounded border over the cover so the pink frame surrounds the ENTIRE card (not just the bottom half)
                    Rectangle fullCardRect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                    using (GraphicsPath fullPath = CreateRoundedPath(fullCardRect, 14))
                    using (Pen topBorderPen = new Pen(
                        Color.FromArgb((int)(hoverProgress * 255), cardHoverBorderColor.R, cardHoverBorderColor.G, cardHoverBorderColor.B),
                        1.1f + hoverProgress * 0.9f))
                    {
                        g.DrawPath(topBorderPen, fullPath);
                    }
                }
            };

            Label name = new Label
            {
                Location = new Point(16, 252),
                Size = new Size(GameCardWidth - 32, 34),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Text = game.GameName,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };

            string ratingText = game.RatingCount > 0
                ? "★ " + game.AverageRating.ToString("0.0") + " / 5"
                : "★ New";

            Label rating = new Label
            {
                Location = new Point(16, 290),
                Size = new Size(150, 24),
                ForeColor = Color.FromArgb(255, 196, 82),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Text = ratingText,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };

            Label priceBadge = new Label
            {
                Location = new Point(16, 330),
                Size = new Size(isFree ? 84 : 96, 32),
                ForeColor = isFree ? freeBadgeFg : Color.White,
                BackColor = isFree ? freeBadgeBg : Color.FromArgb(46, 34, 62),
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Text = isFree ? "FREE" : "$" + game.Price.ToString("0.00"),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            ApplyRoundedRegion(priceBadge, 8);

            Label platformBadge = new Label
            {
                Location = new Point(GameCardWidth - 62, 333),
                Size = new Size(46, 26),
                ForeColor = Color.FromArgb(175, 165, 195),
                BackColor = Color.FromArgb(35, 26, 48),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Text = "PC",
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            ApplyRoundedRegion(platformBadge, 6);

            LoadPicture(cover, game.CoverImage);

            EventHandler openDetails = (sender, e) => OpenGameDetails(game, true);

            EventHandler onEnter = (sender, e) =>
            {
                if (!isHovered)
                {
                    isHovered = true;
                    cardAnimTimer.Start();
                }
            };

            EventHandler onLeave = (sender, e) =>
            {
                Point clientPt = card.PointToClient(Cursor.Position);
                if (!card.ClientRectangle.Contains(clientPt))
                {
                    isHovered = false;
                    cardAnimTimer.Start();
                }
            };

            foreach (Control c in new Control[] { card, cover, name, rating, priceBadge, platformBadge })
            {
                c.Click += openDetails;
                c.MouseEnter += onEnter;
                c.MouseLeave += onLeave;
            }

            card.Controls.Add(cover);
            card.Controls.Add(name);
            card.Controls.Add(rating);
            card.Controls.Add(priceBadge);
            card.Controls.Add(platformBadge);

            return card;
        }
        private void RefreshCachedPage(UserControl page)
        {
            if (page == null || page.IsDisposed)
                return;

            switch (page)
            {
                case StorePage storePage:
                    storePage.RefreshData();
                    break;

                case LibraryPage libraryPage:
                    libraryPage.RefreshData();
                    break;

                case WishlistPage wishlistPage:
                    wishlistPage.RefreshData();
                    break;
            }
        }


        private void LoadPicture(PictureBox pictureBox, string imagePath)
        {
            if (pictureBox == null || pictureBox.IsDisposed ||
                pictureBox.Disposing || string.IsNullOrWhiteSpace(imagePath))
                return;

            ClearPicture(pictureBox);

            // رقم الطلب يمنع ظهور صورة قديمة إذا تغيّرت صورة البطاقة.
            int requestId = pictureBox.GetHashCode();
            pictureBox.Tag = requestId;

            try
            {
                // الصور الموجودة على الإنترنت.
                if (Uri.TryCreate(imagePath, UriKind.Absolute, out Uri imageUri) &&
                    (imageUri.Scheme == Uri.UriSchemeHttp ||
                     imageUri.Scheme == Uri.UriSchemeHttps))
                {
                    WebClient client = new WebClient();
                    pictureBox.Tag = client;

                    client.DownloadDataCompleted += (sender, e) =>
                    {
                        WebClient completedClient = sender as WebClient;

                        if (pictureBox.IsDisposed || pictureBox.Disposing ||
                            pictureBox.Tag != completedClient)
                        {
                            completedClient?.Dispose();
                            return;
                        }

                        pictureBox.Tag = null;
                        completedClient?.Dispose();

                        if (e.Cancelled || e.Error != null || e.Result == null)
                            return;

                        Bitmap croppedImage = null;

                        try
                        {
                            using (MemoryStream stream = new MemoryStream(e.Result))
                            using (Image downloaded = Image.FromStream(stream))
                            {
                                croppedImage = CreateCoverImage(
                                    downloaded,
                                    GameCoverWidth,
                                    GameCoverHeight);
                            }

                            if (pictureBox.IsDisposed || pictureBox.Disposing)
                            {
                                croppedImage?.Dispose();
                                return;
                            }

                            ClearPicture(pictureBox);
                            pictureBox.Image = croppedImage;
                            croppedImage = null;
                        }
                        catch
                        {
                            croppedImage?.Dispose();
                        }
                    };

                    client.DownloadDataAsync(imageUri);
                    return;
                }

                // الصور المحلية.
                string fullPath = Path.IsPathRooted(imagePath)
                    ? imagePath
                    : Path.Combine(Application.StartupPath, imagePath);

                if (!File.Exists(fullPath))
                    return;

                Task.Run(() =>
                {
                    Bitmap loadedImage = null;

                    try
                    {
                        using (Image original = Image.FromFile(fullPath))
                        {
                            loadedImage = CreateCoverImage(
                                original,
                                GameCoverWidth,
                                GameCoverHeight);
                        }
                    }
                    catch
                    {
                        loadedImage?.Dispose();
                        return;
                    }

                    if (pictureBox.IsDisposed || pictureBox.Disposing)
                    {
                        loadedImage?.Dispose();
                        return;
                    }

                    try
                    {
                        if (!pictureBox.IsHandleCreated)
                        {
                            loadedImage.Dispose();
                            return;
                        }

                        pictureBox.BeginInvoke(new Action(() =>
                        {
                            if (pictureBox.IsDisposed || pictureBox.Disposing)
                            {
                                loadedImage.Dispose();
                                return;
                            }

                            ClearPicture(pictureBox);
                            pictureBox.Image = loadedImage;
                        }));
                    }
                    catch
                    {
                        loadedImage.Dispose();
                    }
                });
            }
            catch
            {
                ClearPicture(pictureBox);
            }
        }


        private void ClearPicture(PictureBox pictureBox)
        {
            if (pictureBox == null) return;

            if (pictureBox.Tag is WebClient client)
            {
                pictureBox.Tag = null;
                try { client.CancelAsync(); } catch { }
                client.Dispose();
            }

            if (pictureBox.Image != null)
            {
                Image oldImage = pictureBox.Image;
                pictureBox.Image = null;
                oldImage.Dispose();
            }
        }

        private void DisposeControlImages(Control control)
        {
            if (control is PictureBox pictureBox)
                ClearPicture(pictureBox);

            foreach (Control child in control.Controls)
                DisposeControlImages(child);
        }

        private void ConfigureHorizontalScrolling(FlowLayoutPanel flowPanel)
        {
            if (flowPanel == null) return;

            flowPanel.AutoScroll = true;
            flowPanel.WrapContents = false;
            flowPanel.FlowDirection = FlowDirection.LeftToRight;
            flowPanel.Padding = new Padding(0);
            flowPanel.AutoScrollMinSize = Size.Empty;

            flowPanel.HorizontalScroll.Enabled = true;
            flowPanel.VerticalScroll.Enabled = false;
        }

        private void ScrollGames(FlowLayoutPanel flowPanel, int amount)
        {
            if (flowPanel == null) return;

            int currentPosition = -flowPanel.AutoScrollPosition.X;
            int maximumPosition = GetMaximumScrollPosition(flowPanel);
            int newPosition = Math.Max(0, Math.Min(currentPosition + amount, maximumPosition));

            flowPanel.AutoScrollPosition = new Point(newPosition, 0);
            UpdateArrowsForFlow(flowPanel);
        }

        private int GetMaximumScrollPosition(FlowLayoutPanel flowPanel)
        {
            if (flowPanel == null) return 0;
            flowPanel.PerformLayout();
            int maximumPosition = flowPanel.DisplayRectangle.Width - flowPanel.ClientSize.Width;
            return Math.Max(0, maximumPosition);
        }

        private void SetupCarouselHover(
            Panel carouselPanel,
            FlowLayoutPanel flowPanel,
            Button leftButton,
            Button rightButton)
        {
            leftButton.Visible = false;
            rightButton.Visible = false;

            carouselPanel.MouseEnter += (s, e) => UpdateCarouselArrows(carouselPanel, flowPanel, leftButton, rightButton);
            carouselPanel.MouseLeave += (s, e) => HideArrowsIfPointerOutside(carouselPanel, leftButton, rightButton);

            flowPanel.MouseEnter += (s, e) => UpdateCarouselArrows(carouselPanel, flowPanel, leftButton, rightButton);
            flowPanel.MouseLeave += (s, e) => HideArrowsIfPointerOutside(carouselPanel, leftButton, rightButton);

            leftButton.MouseEnter += (s, e) => UpdateCarouselArrows(carouselPanel, flowPanel, leftButton, rightButton);
            rightButton.MouseEnter += (s, e) => UpdateCarouselArrows(carouselPanel, flowPanel, leftButton, rightButton);

            leftButton.MouseLeave += (s, e) => HideArrowsIfPointerOutside(carouselPanel, leftButton, rightButton);
            rightButton.MouseLeave += (s, e) => HideArrowsIfPointerOutside(carouselPanel, leftButton, rightButton);
        }

        private void AttachCardHoverEvents(
            Control control,
            Panel carouselPanel,
            FlowLayoutPanel flowPanel,
            Button leftButton,
            Button rightButton)
        {
            control.MouseEnter += (s, e) => UpdateCarouselArrows(carouselPanel, flowPanel, leftButton, rightButton);
            control.MouseLeave += (s, e) => HideArrowsIfPointerOutside(carouselPanel, leftButton, rightButton);

            foreach (Control child in control.Controls)
                AttachCardHoverEvents(child, carouselPanel, flowPanel, leftButton, rightButton);
        }

        private void HideArrowsIfPointerOutside(Panel carouselPanel, Button leftButton, Button rightButton)
        {
            if (carouselPanel == null || carouselPanel.IsDisposed) return;
            Rectangle bounds = carouselPanel.RectangleToScreen(carouselPanel.ClientRectangle);
            if (!bounds.Contains(Cursor.Position))
            {
                leftButton.Visible = false;
                rightButton.Visible = false;
            }
        }

        private void UpdateCarouselArrows(
            Panel carouselPanel,
            FlowLayoutPanel flowPanel,
            Button leftButton,
            Button rightButton)
        {
            if (carouselPanel == null || flowPanel == null || !carouselPanel.Visible || !flowPanel.Visible)
                return;

            Rectangle bounds = carouselPanel.RectangleToScreen(carouselPanel.ClientRectangle);
            if (!bounds.Contains(Cursor.Position))
            {
                leftButton.Visible = false;
                rightButton.Visible = false;
                return;
            }

            int maximumPosition = GetMaximumScrollPosition(flowPanel);
            int currentPosition = -flowPanel.AutoScrollPosition.X;

            leftButton.Visible = currentPosition > 0;
            rightButton.Visible = currentPosition < maximumPosition;

            leftButton.BringToFront();
            rightButton.BringToFront();
        }

        private void UpdateArrowsForFlow(FlowLayoutPanel flowPanel)
        {
            if (flowPanel == flpGames)
                UpdateCarouselArrows(pnlDiscover, flpGames, btnDiscoverLeft, btnDiscoverRight);
            else if (flowPanel == flpRecommended)
                UpdateCarouselArrows(pnlRecommended, flpRecommended, btnRecommendedLeft, btnRecommendedRight);
        }

        private void UpdateDiscoverArrows() => UpdateCarouselArrows(pnlDiscover, flpGames, btnDiscoverLeft, btnDiscoverRight);
        private void UpdateRecommendedArrows() => UpdateCarouselArrows(pnlRecommended, flpRecommended, btnRecommendedLeft, btnRecommendedRight);

        private void ConfigureArrowButton(Button button, string controlName, string symbol)
        {
            button.BackColor = Color.FromArgb(44, 32, 58);
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = accentColor;
            button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            button.ForeColor = Color.White;
            button.Size = new Size(42, 54);
            button.Name = controlName;
            button.Text = symbol;
            button.UseVisualStyleBackColor = false;
            button.Visible = false;
            ApplyRoundedRegion(button, 12);
        }

        private void PositionArrowButtons()
        {
            if (pnlDiscover == null || pnlRecommended == null) return;

            int discoverY = Math.Max(0, (flpGames.Top + (flpGames.Height / 2)) - 27);
            int recommendedY = Math.Max(0, (flpRecommended.Top + (flpRecommended.Height / 2)) - 27);

            btnDiscoverLeft.Location = new Point(10, discoverY);
            btnDiscoverRight.Location = new Point(pnlDiscover.ClientSize.Width - 52, discoverY);

            btnRecommendedLeft.Location = new Point(10, recommendedY);
            btnRecommendedRight.Location = new Point(pnlRecommended.ClientSize.Width - 52, recommendedY);

            btnDiscoverLeft.BringToFront();
            btnDiscoverRight.BringToFront();
            btnRecommendedLeft.BringToFront();
            btnRecommendedRight.BringToFront();
        }


        // تخزين الصفحات التي نريد إعادة استخدامها.
        

        private void ShowPage<TPage>(Func<TPage> pageFactory)
            where TPage : UserControl
        {
            if (isClosing || pageFactory == null)
                return;

            Type pageType = typeof(TPage);

            // إذا كانت الصفحة الحالية من النوع نفسه، لا ننشئ نسخة جديدة.
            if (currentPage != null &&
                currentPage.GetType() == pageType)
                return;

            // الصفحات التي نريد الاحتفاظ بها وإعادة استخدامها.
            bool shouldCache =
                pageType == typeof(StorePage) ||
                pageType == typeof(LibraryPage) ||
                pageType == typeof(WishlistPage);

            if (shouldCache)
            {
                bool pageAlreadyCached =
                    cachedPages.TryGetValue(pageType, out UserControl cachedPage) &&
                    cachedPage != null &&
                    !cachedPage.IsDisposed;

                if (!pageAlreadyCached)
                {
                    TPage newPage = pageFactory();

                    if (newPage == null)
                        return;

                    cachedPage = newPage;
                    cachedPages[pageType] = cachedPage;
                }
                else
                {
                    // تحديث البيانات عند العودة إلى الصفحة المخزنة.
                    RefreshCachedPage(cachedPage);
                }

                ShowPage(cachedPage);
                return;
            }

            // بقية الصفحات تُنشأ عند الحاجة فقط.
            TPage page = pageFactory();

            if (page == null)
                return;

            ShowPage((UserControl)page);
        }

        private void ShowPage(UserControl page)
        {
            if (isClosing || page == null || page.IsDisposed)
                return;

            if (currentPage == page)
                return;

            // إذا كانت الصفحة المعروضة من النوع نفسه، فلا نكرر عرضها.
            if (currentPage != null &&
                currentPage.GetType() == page.GetType())
            {
                if (page != currentPage && !IsCachedPage(page))
                    page.Dispose();

                return;
            }

            // إخفاء الصفحة السابقة بدل التخلص منها إذا كانت مخزنة.
            if (currentPage != null)
            {
                pnlMain.Controls.Remove(currentPage);

                if (!IsCachedPage(currentPage))
                    currentPage.Dispose();

                currentPage = null;
            }

            currentPage = page;
            currentPage.Dock = DockStyle.Fill;
            currentPage.Visible = true;

            if (!pnlMain.Controls.Contains(currentPage))
                pnlMain.Controls.Add(currentPage);

            currentPage.BringToFront();
        }

        private bool IsCachedPage(UserControl page)
        {
            if (page == null)
                return false;

            return cachedPages.TryGetValue(
                page.GetType(),
                out UserControl cachedPage
            ) && ReferenceEquals(cachedPage, page);
        }

        private void HideHome()
        {
            pnlTopBar.Visible = false;
            pnlFeatured.Visible = false;
            pnlDiscover.Visible = false;
            pnlRecommended.Visible = false;

            featuredTimer?.Stop();
        }

        private void ShowHome()
        {
            if (currentPage != null)
            {
                pnlMain.Controls.Remove(currentPage);

                if (!IsCachedPage(currentPage))
                    currentPage.Dispose();

                currentPage = null;
            }

            pnlTopBar.Visible = true;
            pnlFeatured.Visible = true;
            pnlDiscover.Visible = true;
            pnlRecommended.Visible = true;

            pnlTopBar.BringToFront();
            pnlFeatured.BringToFront();
            pnlDiscover.BringToFront();
            pnlRecommended.BringToFront();

            if (featuredGames.Count > 1 && featuredTimer != null)
                featuredTimer.Start();

            PositionArrowButtons();
            UpdateDiscoverArrows();
            UpdateRecommendedArrows();
        }


        private void SetActiveButton(Button activeButton)
        {
            currentActiveNavButton = activeButton;
            Button[] buttons = { btnHome, btnStore, btnLibrary, btnWishlist, btnAddGame };

            foreach (Button button in buttons)
            {
                if (button == null) continue;
                button.BackColor = sidebarColor;
                button.ForeColor = (button == activeButton) ? Color.White : Color.FromArgb(185, 178, 205);
                button.Font = new Font("Segoe UI", 10.5F, (button == activeButton) ? FontStyle.Bold : FontStyle.Regular);
                button.Invalidate();
            }
        }

        public void OpenGameDetails(Game game) => OpenGameDetails(game, false);

        private void OpenGameDetails(Game game, bool returnToHome)
        {
            if (game == null)
                return;

            HideHome();

            GameDetailsPage detailsPage = new GameDetailsPage(
                game,
                CurrentUserId,
                CurrentDisplayName
            );

            detailsPage.BackRequested += () =>
            {
                if (returnToHome)
                {
                    ShowHome();
                    SetActiveButton(btnHome);
                }
                else
                {
                    ShowPage<StorePage>(() =>
                    {
                        var storePage = new StorePage(CurrentDisplayName);
                        storePage.LogoutRequested += btnLogout_Click;
                        return storePage;
                    });

                    SetActiveButton(btnStore);
                }
            };

            ShowPage(detailsPage);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowHome();
            SetActiveButton(btnHome);
        }

        private void btnStore_Click(object sender, EventArgs e)
        {
            HideHome();

            ShowPage<StorePage>(() =>
            {
                var page = new StorePage(CurrentDisplayName);
                page.LogoutRequested += btnLogout_Click;
                return page;
            });

            SetActiveButton(btnStore);
        }

        private void btnLibrary_Click(object sender, EventArgs e)
        {
            HideHome();

            ShowPage<LibraryPage>(() =>
            {
                var page = new LibraryPage(CurrentUserId, CurrentDisplayName);
                page.LogoutRequested += btnLogout_Click;
                return page;
            });

            SetActiveButton(btnLibrary);
        }

        private void btnWishlist_Click(object sender, EventArgs e)
        {
            HideHome();

            ShowPage<WishlistPage>(() =>
            {
                var page = new WishlistPage(CurrentUserId, CurrentDisplayName);
                page.LogoutRequested += btnLogout_Click;
                return page;
            });

            SetActiveButton(btnWishlist);
        }

        private void btnAddGame_Click(object sender, EventArgs e)
        {
            HideHome();

            ShowPage<AddGamePage>(() => new AddGamePage());

            SetActiveButton(btnAddGame);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            List<Game> filteredGames = string.IsNullOrWhiteSpace(searchText)
                ? allGames
                : allGames.FindAll(game =>
                    game != null &&
                    !string.IsNullOrEmpty(game.GameName) &&
                    game.GameName.IndexOf(
                        searchText,
                        StringComparison.OrdinalIgnoreCase
                    ) >= 0
                );

            PopulateGameCarousel(flpGames, filteredGames);
        }

        private void CreateLogoutButton()
        {
            btnLogout = new Button
            {
                Name = "btnLogout",
                Text = "Logout",
                Size = new Size(102, 42),
                Location = new Point(535, 11),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(58, 30, 46),
                ForeColor = Color.FromArgb(245, 215, 225),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };

            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(165, 52, 78);
            btnLogout.Click += btnLogout_Click;

            pnlTopBar.Controls.Add(btnLogout);

            ApplyRoundedRegion(btnLogout, 12);
            btnLogout.BringToFront();
        }

        private void PositionHeaderControls()
        {
            if (pnlTopBar == null ||
                pnlUser == null ||
                btnLogout == null ||
                pnlSearch == null)
                return;

            int barWidth = pnlTopBar.ClientSize.Width;
            int rightMargin = 4;
            int gap = 10;

            pnlUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            int userX = Math.Max(0, barWidth - pnlUser.Width - rightMargin);
            int logoutX = Math.Max(0, userX - btnLogout.Width - gap);

            pnlUser.Location = new Point(userX, 10);
            btnLogout.Location = new Point(logoutX, 11);

            int searchMaxWidth = Math.Max(220, logoutX - 24);
            int searchWidth = Math.Min(430, searchMaxWidth);

            pnlSearch.Location = new Point(4, 10);
            pnlSearch.Size = new Size(searchWidth, 44);

            txtSearch.Size = new Size(
                Math.Max(140, searchWidth - 58),
                25
            );

            ApplyRoundedRegion(pnlSearch, 12);
            ApplyRoundedRegion(pnlUser, 12);
            ApplyRoundedRegion(btnLogout, 12);

            pnlUser.BringToFront();
            btnLogout.BringToFront();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
                appContext.ShowAuthForm();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            isClosing = true;

            if (featuredTimer != null)
            {
                featuredTimer.Stop();
                featuredTimer.Dispose();
                featuredTimer = null;
            }

            featuredImageRequestId++;
            CancelFeaturedImageRequest();
            ClearFeaturedImage();

            foreach (Control control in flpGames.Controls)
                DisposeControlImages(control);

            foreach (Control control in flpRecommended.Controls)
                DisposeControlImages(control);

            // التخلص من الصفحات المخزنة.
            foreach (UserControl page in cachedPages.Values)
            {
                if (page != null && !page.IsDisposed)
                    page.Dispose();
            }

            cachedPages.Clear();

            // التخلص من الصفحة الحالية إن لم تكن مخزنة.
            if (currentPage != null)
            {
                if (!currentPage.IsDisposed && !IsCachedPage(currentPage))
                    currentPage.Dispose();

                currentPage = null;
            }

            base.OnFormClosed(e);
        }
    }
}