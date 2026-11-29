
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net.Http;
using System.Windows.Forms;

namespace alSati_store
{
    public partial class GameDetailsPage : UserControl
    {
        private static readonly HttpClient httpClient = new HttpClient();

        private readonly Color backgroundColor = Color.FromArgb(15, 11, 22);
        private readonly Color panelColor = Color.FromArgb(27, 20, 36);
        private readonly Color panelBorderColor = Color.FromArgb(52, 39, 68);
        private readonly Color accentColor = Color.FromArgb(215, 72, 134);
        private readonly Color mutedTextColor = Color.FromArgb(177, 165, 191);

        private readonly Color buyButtonColor = Color.FromArgb(139, 74, 190);
        private readonly Color wishlistButtonColor = Color.FromArgb(48, 34, 62);

        private Game currentGame;
        private readonly int currentUserId;
        private readonly string currentDisplayName;

        private readonly List<Image> loadedImages = new List<Image>();
        private readonly List<Label> ratingStars = new List<Label>();

        private int selectedRating = 0;
        private bool canRateGame = false;
        private bool isUpdatingLayout = false;
        private bool isGameFavorite = false;
        private bool isGameOwned = false;

        private readonly ToolTip ratingToolTip = new ToolTip();

        private System.Windows.Forms.Timer buyHoverTimer;
        private System.Windows.Forms.Timer wishlistHoverTimer;

        private float buyHoverProgress = 0f;
        private float wishlistHoverProgress = 0f;

        private bool buyHoverTarget = false;
        private bool wishlistHoverTarget = false;

        public event Action BackRequested;

        public GameDetailsPage(Game game, int userId, string displayName)
        {
            InitializeComponent();

            currentGame = game;
            currentUserId = userId;
            currentDisplayName = displayName;

            ApplyCinematicStyle();
            ConfigureResponsiveLayout();
            InitializeButtonAnimations();

            Resize += (s, e) => ConfigureResponsiveLayout();
            HandleCreated += (s, e) => ConfigureResponsiveLayout();

            lblDetailsUserName.Text =
                string.IsNullOrWhiteSpace(currentDisplayName)
                    ? "Player"
                    : currentDisplayName;

            btnBack.Click += (s, e) => BackRequested?.Invoke();
            btnAddToWishlist.Click += btnAddToWishlist_Click;
            btnBuyGame.Click += btnBuyGame_Click;

            LoadGameDetails();
            UpdateWishlistButton();
            UpdatePurchaseButton();
            LoadRatingSystem();
        }

        private void ApplyCinematicStyle()
        {
            BackColor = backgroundColor;

            pnlDetailsHeader.BackColor = Color.FromArgb(24, 18, 33);
            pnlDetailsUser.BackColor = Color.FromArgb(43, 29, 55);

            pnlGamePreview.BackColor = Color.FromArgb(20, 14, 29);
            picMainGame.BackColor = Color.FromArgb(12, 9, 18);
            picMainGame.SizeMode = PictureBoxSizeMode.Zoom;

            flpGameScreenshots.BackColor = Color.FromArgb(20, 14, 29);
            flpGameScreenshots.WrapContents = false;
            flpGameScreenshots.AutoScroll = true;

            pnlGameInformation.BackColor = panelColor;
            pnlAbout.BackColor = panelColor;
            pnlCategories.BackColor = panelColor;
            pnlGameMetadata.BackColor = panelColor;
            pnlPurchase.BackColor = Color.FromArgb(37, 25, 51);

            lblDetailsGameTitle.Font =
                new Font("Segoe UI", 23F, FontStyle.Bold);

            lblDetailsGameTitle.ForeColor = Color.White;

            lblRatingAverage.Font =
                new Font("Segoe UI", 12F, FontStyle.Bold);

            lblRatingAverage.ForeColor = Color.FromArgb(232, 185, 79);

            lblRatingCount.Font = new Font("Segoe UI", 9.5F);
            lblRatingCount.ForeColor = mutedTextColor;

            lblAboutTitle.Font =
                new Font("Segoe UI", 16F, FontStyle.Bold);

            lblAboutTitle.ForeColor = Color.White;

            lblCategoriesTitle.Font =
                new Font("Segoe UI", 13F, FontStyle.Bold);

            lblCategoriesTitle.ForeColor = Color.White;

            lblGameDescription.ForeColor =
                Color.FromArgb(195, 188, 207);

            lblGameDescription.Font = new Font("Segoe UI", 10.5F);

            lblDeveloper.ForeColor = Color.FromArgb(195, 188, 207);
            lblPublisher.ForeColor = Color.FromArgb(195, 188, 207);
            lblReleaseDate.ForeColor = Color.FromArgb(195, 188, 207);

            lblDeveloper.Font = new Font("Segoe UI", 10F);
            lblPublisher.Font = new Font("Segoe UI", 10F);
            lblReleaseDate.Font = new Font("Segoe UI", 10F);

            lblDetailsPrice.Font =
                new Font("Segoe UI", 25F, FontStyle.Bold);

            lblDetailsPrice.ForeColor = Color.White;
            lblDetailsPrice.AutoSize = false;
            lblDetailsPrice.TextAlign = ContentAlignment.MiddleLeft;

            StyleButton(btnBuyGame, buyButtonColor);
            StyleButton(btnAddToWishlist, wishlistButtonColor);

            btnBuyGame.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddToWishlist.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.BackColor = Color.Transparent;
            btnBack.ForeColor = Color.FromArgb(215, 170, 220);
            btnBack.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBack.Cursor = Cursors.Hand;

            btnBack.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(45, 30, 55);

            pnlGamePreview.Paint += DrawPanelBorder;
            pnlGameInformation.Paint += DrawPanelBorder;
            pnlAbout.Paint += DrawPanelBorder;
            pnlCategories.Paint += DrawPanelBorder;
            pnlGameMetadata.Paint += DrawPanelBorder;
            pnlPurchase.Paint += DrawPurchasePanel;

            picMainGame.Paint += DrawImageOverlay;

            ApplyRoundedRegion(pnlDetailsUser, 12);
        }

        private void InitializeButtonAnimations()
        {
            btnBuyGame.Text = string.Empty;
            btnAddToWishlist.Text = string.Empty;

            btnBuyGame.FlatStyle = FlatStyle.Flat;
            btnBuyGame.FlatAppearance.BorderSize = 0;
            btnBuyGame.UseVisualStyleBackColor = false;
            btnBuyGame.Cursor = Cursors.Hand;

            btnAddToWishlist.FlatStyle = FlatStyle.Flat;
            btnAddToWishlist.FlatAppearance.BorderSize = 0;
            btnAddToWishlist.UseVisualStyleBackColor = false;
            btnAddToWishlist.Cursor = Cursors.Hand;

            buyHoverTimer = new System.Windows.Forms.Timer
            {
                Interval = 15
            };

            wishlistHoverTimer = new System.Windows.Forms.Timer
            {
                Interval = 15
            };

            buyHoverTimer.Tick += (s, e) =>
            {
                buyHoverProgress = UpdateHoverProgress(
                    buyHoverProgress,
                    buyHoverTarget);

                btnBuyGame.Invalidate();

                if (Math.Abs((buyHoverTarget ? 1f : 0f) - buyHoverProgress) < 0.08f)
                {
                    buyHoverProgress = buyHoverTarget ? 1f : 0f;
                    buyHoverTimer.Stop();
                    btnBuyGame.Invalidate();
                }
            };

            wishlistHoverTimer.Tick += (s, e) =>
            {
                wishlistHoverProgress = UpdateHoverProgress(
                    wishlistHoverProgress,
                    wishlistHoverTarget);

                btnAddToWishlist.Invalidate();

                if (Math.Abs((wishlistHoverTarget ? 1f : 0f) - wishlistHoverProgress) < 0.08f)
                {
                    wishlistHoverProgress = wishlistHoverTarget ? 1f : 0f;
                    wishlistHoverTimer.Stop();
                    btnAddToWishlist.Invalidate();
                }
            };

            btnBuyGame.MouseEnter += (s, e) =>
            {
                if (!btnBuyGame.Enabled)
                    return;

                buyHoverTarget = true;
                buyHoverTimer.Start();
            };

            btnBuyGame.MouseLeave += (s, e) =>
            {
                buyHoverTarget = false;
                buyHoverTimer.Start();
            };

            btnAddToWishlist.MouseEnter += (s, e) =>
            {
                wishlistHoverTarget = true;
                wishlistHoverTimer.Start();
            };

            btnAddToWishlist.MouseLeave += (s, e) =>
            {
                wishlistHoverTarget = false;
                wishlistHoverTimer.Start();
            };

            btnBuyGame.Paint += DrawBuyButton;
            btnAddToWishlist.Paint += DrawWishlistButton;

            ApplyRoundedRegion(btnBuyGame, 12);
            ApplyRoundedRegion(btnAddToWishlist, 12);
        }

        private float UpdateHoverProgress(float progress, bool target)
        {
            float targetValue = target ? 1f : 0f;

            progress += (targetValue - progress) * 0.28f;

            return Math.Max(0f, Math.Min(1f, progress));
        }

        private Color BlendColors(Color first, Color second, float amount)
        {
            amount = Math.Max(0f, Math.Min(1f, amount));

            return Color.FromArgb(
                (int)(first.A + (second.A - first.A) * amount),
                (int)(first.R + (second.R - first.R) * amount),
                (int)(first.G + (second.G - first.G) * amount),
                (int)(first.B + (second.B - first.B) * amount));
        }

        private void DrawBuyButton(object sender, PaintEventArgs e)
        {
            Button button = sender as Button;

            if (button == null || button.Width <= 0 || button.Height <= 0)
                return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Rectangle rect = new Rectangle(
                1,
                1,
                button.Width - 3,
                button.Height - 3);

            if (isGameOwned || !button.Enabled)
            {
                using (GraphicsPath path = CreateRoundedPath(rect, 12))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(48, 112, 91)))
                {
                    g.FillPath(brush, path);
                }

                DrawButtonText(
                    g,
                    button,
                    button.Text,
                    Color.FromArgb(220, 255, 235),
                    0);

                return;
            }

            Color startColor = BlendColors(
                buyButtonColor,
                Color.FromArgb(222, 74, 138),
                buyHoverProgress);

            Color endColor = BlendColors(
                Color.FromArgb(112, 54, 157),
                Color.FromArgb(172, 52, 112),
                buyHoverProgress);

            using (GraphicsPath path = CreateRoundedPath(rect, 12))
            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                startColor,
                endColor,
                LinearGradientMode.Horizontal))
            {
                g.FillPath(brush, path);

                if (buyHoverProgress > 0.01f)
                {
                    int glowAlpha = (int)(buyHoverProgress * 36);

                    using (SolidBrush glow = new SolidBrush(
                        Color.FromArgb(glowAlpha, 255, 255, 255)))
                    {
                        g.FillPath(glow, path);
                    }

                    using (Pen borderPen = new Pen(
                        Color.FromArgb(
                            (int)(buyHoverProgress * 150),
                            215,
                            72,
                            134),
                        1.5f))
                    {
                        g.DrawPath(borderPen, path);
                    }
                }
            }

            Color textColor = BlendColors(
                Color.White,
                Color.FromArgb(255, 225, 240),
                buyHoverProgress);

            int textOffset = (int)Math.Round(buyHoverProgress * 6f);

            DrawButtonText(
                g,
                button,
                button.Text,
                textColor,
                textOffset);
        }

        private void DrawWishlistButton(object sender, PaintEventArgs e)
        {
            Button button = sender as Button;

            if (button == null || button.Width <= 0 || button.Height <= 0)
                return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Rectangle rect = new Rectangle(
                1,
                1,
                button.Width - 3,
                button.Height - 3);

            Color baseColor = wishlistButtonColor;

            Color hoverColor = Color.FromArgb(44, 31, 60);

            Color background = BlendColors(
                baseColor,
                hoverColor,
                wishlistHoverProgress);

            using (GraphicsPath path = CreateRoundedPath(rect, 12))
            using (SolidBrush brush = new SolidBrush(background))
            {
                g.FillPath(brush, path);

                if (isGameFavorite)
                {
                    using (Pen favoriteBorder = new Pen(
                        Color.FromArgb(120, 215, 72, 134),
                        1f))
                    {
                        g.DrawPath(favoriteBorder, path);
                    }
                }
                else
                {
                    using (Pen normalBorder = new Pen(
                        Color.FromArgb(115, 67, 133),
                        1f))
                    {
                        g.DrawPath(normalBorder, path);
                    }
                }

                if (wishlistHoverProgress > 0.01f)
                {
                    using (Pen hoverBorder = new Pen(
                        Color.FromArgb(
                            (int)(wishlistHoverProgress * 120),
                            215,
                            72,
                            134),
                        1.5f))
                    {
                        g.DrawPath(hoverBorder, path);
                    }

                    int indicatorHeight = (int)(
                        (button.Height - 28) * wishlistHoverProgress);

                    int indicatorAlpha = (int)(
                        wishlistHoverProgress * 220);

                    if (indicatorHeight > 0)
                    {
                        using (SolidBrush indicator = new SolidBrush(
                            Color.FromArgb(
                                indicatorAlpha,
                                255,
                                165,
                                205)))
                        {
                            g.FillRoundedRectangle(
                                indicator,
                                new Rectangle(
                                    5,
                                    (button.Height - indicatorHeight) / 2,
                                    3,
                                    indicatorHeight),
                                2);
                        }
                    }
                }
            }

            Color normalText = isGameFavorite
                ? Color.FromArgb(255, 157, 195)
                : Color.FromArgb(185, 178, 205);

            Color textColor = BlendColors(
                normalText,
                Color.White,
                wishlistHoverProgress);

            int textOffset = (int)Math.Round(
                wishlistHoverProgress * 6f);

            DrawButtonText(
                g,
                button,
                button.Text,
                textColor,
                textOffset);
        }

        private void DrawButtonText(
            Graphics g,
            Button button,
            string text,
            Color color,
            int horizontalOffset)
        {
            Rectangle textRect = button.ClientRectangle;

            textRect.X += horizontalOffset;
            textRect.Width -= horizontalOffset;

            TextRenderer.DrawText(
                g,
                text,
                button.Font,
                textRect,
                color,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix);
        }

        private void StyleButton(Button button, Color normal)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = normal;
            button.ForeColor = Color.White;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        private void DrawPanelBorder(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;

            if (panel == null || panel.Width <= 1 || panel.Height <= 1)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen pen = new Pen(panelBorderColor, 1))
            {
                e.Graphics.DrawRectangle(
                    pen,
                    0,
                    0,
                    panel.Width - 1,
                    panel.Height - 1);
            }
        }

        private void DrawPurchasePanel(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;

            if (panel == null || panel.Width <= 0 || panel.Height <= 0)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (LinearGradientBrush brush = new LinearGradientBrush(
                panel.ClientRectangle,
                Color.FromArgb(52, 31, 70),
                Color.FromArgb(29, 20, 42),
                LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(brush, panel.ClientRectangle);
            }

            using (Pen pen = new Pen(Color.FromArgb(105, 65, 125), 1))
            {
                e.Graphics.DrawRectangle(
                    pen,
                    0,
                    0,
                    panel.Width - 1,
                    panel.Height - 1);
            }

            using (Pen separatorPen = new Pen(
                Color.FromArgb(75, 55, 91), 1))
            {
                e.Graphics.DrawLine(
                    separatorPen,
                    20,
                    65,
                    panel.Width - 20,
                    65);
            }
        }

        private void DrawImageOverlay(object sender, PaintEventArgs e)
        {
            if (picMainGame.Image == null)
                return;

            Rectangle rect = picMainGame.ClientRectangle;

            if (rect.Width <= 0 || rect.Height <= 0)
                return;

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                Color.FromArgb(0, 15, 11, 22),
                Color.FromArgb(35, 15, 11, 22),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private void ApplyRoundedRegion(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0)
                return;

            using (GraphicsPath path = CreateRoundedPath(
                new Rectangle(0, 0, control.Width, control.Height),
                radius))
            {
                control.Region = new Region(path);
            }
        }

        private GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            int diameter = Math.Min(
                radius * 2,
                Math.Min(rect.Width, rect.Height));

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(
                rect.Right - diameter,
                rect.Y,
                diameter,
                diameter,
                270,
                90);

            path.AddArc(
                rect.Right - diameter,
                rect.Bottom - diameter,
                diameter,
                diameter,
                0,
                90);

            path.AddArc(
                rect.X,
                rect.Bottom - diameter,
                diameter,
                diameter,
                90,
                90);

            path.CloseFigure();

            return path;
        }

        private void ConfigureResponsiveLayout()
        {
            if (isUpdatingLayout || IsDisposed || ClientSize.Width <= 0)
                return;

            isUpdatingLayout = true;

            try
            {
                SuspendLayout();

                int left = 24;
                int top = 125;
                int gap = 18;

                int contentWidth = Math.Max(320, ClientSize.Width - 48);

                bool wideLayout = contentWidth >= 900;

                AutoScroll = true;

                pnlGamePreview.Anchor =
                    AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                pnlGameInformation.Anchor =
                    AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                pnlPurchase.Anchor =
                    AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                pnlAbout.Anchor =
                    AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                pnlCategories.Anchor =
                    AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                pnlGameMetadata.Anchor =
                    AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                flpGameScreenshots.Dock = DockStyle.Bottom;
                flpGameScreenshots.Height = 88;
                flpGameScreenshots.WrapContents = false;
                flpGameScreenshots.FlowDirection = FlowDirection.LeftToRight;

                picMainGame.Dock = DockStyle.Fill;
                picMainGame.SendToBack();
                flpGameScreenshots.BringToFront();

                int currentTop = top;

                if (wideLayout)
                {
                    int previewWidth = (int)(contentWidth * 0.63);
                    int infoWidth = contentWidth - previewWidth - gap;

                    int heroHeight = 455;
                    int infoHeight = 275;
                    int purchaseHeight = 180;

                    pnlGamePreview.SetBounds(
                        left,
                        currentTop,
                        previewWidth,
                        heroHeight);

                    int rightX = left + previewWidth + gap;

                    pnlGameInformation.SetBounds(
                        rightX,
                        currentTop,
                        infoWidth,
                        infoHeight);

                    pnlPurchase.SetBounds(
                        rightX,
                        currentTop + infoHeight + gap,
                        infoWidth,
                        purchaseHeight);

                    ConfigureInformationControls(infoWidth, infoHeight);
                    ConfigurePurchaseControls(infoWidth, purchaseHeight, true);

                    currentTop += heroHeight + gap;
                }
                else
                {
                    int previewHeight = Math.Max(
                        350,
                        Math.Min(480, (int)(contentWidth * 0.62)));

                    int infoHeight = 235;
                    int purchaseHeight = 170;

                    pnlGamePreview.SetBounds(
                        left,
                        currentTop,
                        contentWidth,
                        previewHeight);

                    currentTop += previewHeight + gap;

                    pnlGameInformation.SetBounds(
                        left,
                        currentTop,
                        contentWidth,
                        infoHeight);

                    ConfigureInformationControls(contentWidth, infoHeight);

                    currentTop += infoHeight + gap;

                    pnlPurchase.SetBounds(
                        left,
                        currentTop,
                        contentWidth,
                        purchaseHeight);

                    ConfigurePurchaseControls(contentWidth, purchaseHeight, false);

                    currentTop += purchaseHeight + gap;
                }

                int aboutHeight = 190;

                pnlAbout.SetBounds(
                    left,
                    currentTop,
                    contentWidth,
                    aboutHeight);

                lblAboutTitle.SetBounds(22, 16, contentWidth - 44, 30);

                lblGameDescription.SetBounds(
                    22,
                    58,
                    contentWidth - 44,
                    aboutHeight - 75);

                lblGameDescription.Anchor =
                    AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                currentTop += aboutHeight + gap;

                int categoriesHeight = 105;

                pnlCategories.SetBounds(
                    left,
                    currentTop,
                    contentWidth,
                    categoriesHeight);

                lblCategoriesTitle.SetBounds(
                    22,
                    12,
                    contentWidth - 44,
                    28);

                flpDetailsCategories.SetBounds(
                    15,
                    45,
                    contentWidth - 30,
                    48);

                flpDetailsCategories.Anchor =
                    AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                currentTop += categoriesHeight + gap;

                int metadataHeight = 125;

                pnlGameMetadata.SetBounds(
                    left,
                    currentTop,
                    contentWidth,
                    metadataHeight);

                int metadataColumnWidth = (contentWidth - 60) / 3;

                lblDeveloper.SetBounds(
                    20,
                    25,
                    metadataColumnWidth,
                    65);

                lblPublisher.SetBounds(
                    30 + metadataColumnWidth,
                    25,
                    metadataColumnWidth,
                    65);

                lblReleaseDate.SetBounds(
                    40 + metadataColumnWidth * 2,
                    25,
                    metadataColumnWidth,
                    65);

                lblDeveloper.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                lblPublisher.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                lblReleaseDate.Anchor = AnchorStyles.Top | AnchorStyles.Left;

                currentTop += metadataHeight + 35;

                AutoScrollMinSize = new Size(0, currentTop);

                ResumeLayout(true);
            }
            finally
            {
                isUpdatingLayout = false;
            }
        }

        private void ConfigureInformationControls(int width, int height)
        {
            lblDetailsGameTitle.SetBounds(
                20,
                20,
                width - 40,
                Math.Min(95, height / 2));

            lblDetailsGameTitle.Anchor =
                AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            lblDetailsGameTitle.AutoEllipsis = true;

            lblRatingAverage.SetBounds(
                22,
                height - 112,
                width - 44,
                25);

            lblRatingCount.SetBounds(
                22,
                height - 83,
                width - 44,
                20);

            flpRatingStars.SetBounds(
                18,
                height - 55,
                width - 36,
                45);

            flpRatingStars.Anchor =
                AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            flpRatingStars.WrapContents = false;
        }

        private void ConfigurePurchaseControls(
            int width,
            int height,
            bool compact)
        {
            int horizontalPadding = 20;
            int availableWidth = Math.Max(200, width - horizontalPadding * 2);

            lblDetailsPrice.AutoSize = false;
            lblDetailsPrice.TextAlign = ContentAlignment.MiddleLeft;

            lblDetailsPrice.SetBounds(
                horizontalPadding,
                9,
                availableWidth,
                48);

            lblDetailsPrice.Anchor =
                AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            int buttonY = 82;
            int buttonHeight = 48;
            int buttonGap = 10;

            int wishlistWidth;
            int buyWidth;

            if (availableWidth >= 350)
            {
                wishlistWidth = Math.Min(190, (availableWidth - buttonGap) / 2);
                buyWidth = availableWidth - wishlistWidth - buttonGap;
            }
            else
            {
                wishlistWidth = Math.Max(105, (int)(availableWidth * 0.43));
                buyWidth = availableWidth - wishlistWidth - buttonGap;
            }

            btnBuyGame.SetBounds(
                horizontalPadding,
                buttonY,
                buyWidth,
                buttonHeight);

            btnAddToWishlist.SetBounds(
                horizontalPadding + buyWidth + buttonGap,
                buttonY,
                wishlistWidth,
                buttonHeight);

            btnBuyGame.Anchor =
                AnchorStyles.Top | AnchorStyles.Left;

            btnAddToWishlist.Anchor =
                AnchorStyles.Top | AnchorStyles.Left;

            btnBuyGame.Font = new Font(
                "Segoe UI",
                compact ? 9F : 10F,
                FontStyle.Bold);

            btnAddToWishlist.Font = new Font(
                "Segoe UI",
                compact ? 8F : 9F,
                FontStyle.Bold);

            ApplyRoundedRegion(btnBuyGame, 12);
            ApplyRoundedRegion(btnAddToWishlist, 12);

            btnBuyGame.Invalidate();
            btnAddToWishlist.Invalidate();
        }

        private void LoadGameDetails()
        {
            GameRepository repository = new GameRepository();

            lblDetailsGameTitle.Text = currentGame.GameName;
            lblGameDescription.Text = currentGame.Description;
            lblDetailsPrice.Text = FormatGamePrice();

            lblDeveloper.Text = "DEVELOPER\n" + currentGame.Developer;
            lblPublisher.Text = "PUBLISHER\n" + currentGame.Publisher;

            lblReleaseDate.Text = currentGame.ReleaseDate.HasValue
                ? "RELEASE DATE\n" + currentGame.ReleaseDate.Value.ToString("MMMM dd, yyyy")
                : "RELEASE DATE\nUnknown";

            LoadMainImage(currentGame.CoverImage);

            LoadScreenshots(
                repository.GetGameImages(currentGame.GameId));

            LoadCategories(
                repository.GetGameCategories(currentGame.GameId));
        }

        private Image LoadImage(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return null;

            try
            {
                byte[] imageData;

                if (Uri.TryCreate(imagePath, UriKind.Absolute, out Uri uri)
                    && (uri.Scheme == Uri.UriSchemeHttp ||
                        uri.Scheme == Uri.UriSchemeHttps))
                {
                    imageData = httpClient
                        .GetByteArrayAsync(uri)
                        .GetAwaiter()
                        .GetResult();
                }
                else
                {
                    string fullPath = Path.IsPathRooted(imagePath)
                        ? imagePath
                        : Path.Combine(Application.StartupPath, imagePath);

                    if (!File.Exists(fullPath))
                        return null;

                    imageData = File.ReadAllBytes(fullPath);
                }

                using (MemoryStream stream = new MemoryStream(imageData))
                using (Image originalImage = Image.FromStream(stream))
                {
                    Image image = new Bitmap(originalImage);
                    loadedImages.Add(image);

                    return image;
                }
            }
            catch
            {
                return null;
            }
        }

        private Image CloneImage(Image source)
        {
            if (source == null)
                return null;

            Image copy = new Bitmap(source);
            loadedImages.Add(copy);

            return copy;
        }

        private void SetMainImage(Image source)
        {
            Image previousImage = picMainGame.Image;

            picMainGame.Image = CloneImage(source);

            if (previousImage != null)
            {
                loadedImages.Remove(previousImage);
                previousImage.Dispose();
            }

            picMainGame.Invalidate();
        }

        private void LoadMainImage(string imagePath)
        {
            Image image = LoadImage(imagePath);

            if (image != null)
                SetMainImage(image);
        }

        private void LoadScreenshots(List<string> screenshotPaths)
        {
            flpGameScreenshots.Controls.Clear();

            foreach (string path in screenshotPaths)
            {
                Image image = LoadImage(path);

                if (image == null)
                    continue;

                PictureBox thumbnail = new PictureBox
                {
                    Size = new Size(125, 70),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.FromArgb(18, 14, 25),
                    BorderStyle = BorderStyle.None,
                    Cursor = Cursors.Hand,
                    Margin = new Padding(6),
                    Image = CloneImage(image)
                };

                thumbnail.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    bool isHovered = thumbnail.ClientRectangle.Contains(
                        thumbnail.PointToClient(Cursor.Position));

                    Color borderColor = isHovered
                        ? accentColor
                        : panelBorderColor;

                    using (Pen pen = new Pen(borderColor, 2))
                    {
                        e.Graphics.DrawRectangle(
                            pen,
                            1,
                            1,
                            thumbnail.Width - 3,
                            thumbnail.Height - 3);
                    }
                };

                thumbnail.MouseEnter += (s, e) => thumbnail.Invalidate();
                thumbnail.MouseLeave += (s, e) => thumbnail.Invalidate();

                thumbnail.Click += (s, e) =>
                {
                    SetMainImage(image);
                };

                flpGameScreenshots.Controls.Add(thumbnail);
            }
        }

        private void LoadCategories(List<string> categories)
        {
            flpDetailsCategories.Controls.Clear();

            foreach (string category in categories)
            {
                Label categoryLabel = new Label
                {
                    Text = category,
                    AutoSize = true,
                    ForeColor = Color.FromArgb(225, 205, 240),
                    BackColor = Color.FromArgb(53, 37, 72),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Padding = new Padding(13, 6, 13, 6),
                    Margin = new Padding(5, 4, 7, 4),
                    Cursor = Cursors.Default
                };

                categoryLabel.SizeChanged += (s, e) =>
                {
                    ApplyRoundedRegion(categoryLabel, 12);
                };

                categoryLabel.MouseEnter += (s, e) =>
                {
                    categoryLabel.BackColor = Color.FromArgb(85, 48, 91);
                };

                categoryLabel.MouseLeave += (s, e) =>
                {
                    categoryLabel.BackColor = Color.FromArgb(53, 37, 72);
                };

                flpDetailsCategories.Controls.Add(categoryLabel);

                ApplyRoundedRegion(categoryLabel, 12);
            }
        }

        private void UpdateWishlistButton()
        {
            GameRepository repository = new GameRepository();

            isGameFavorite = repository.IsGameInFavorites(
                currentUserId,
                currentGame.GameId);

            btnAddToWishlist.Text = isGameFavorite
                ? "♥  IN WISHLIST"
                : "♡  ADD TO WISHLIST";

            btnAddToWishlist.ForeColor = isGameFavorite
                ? Color.FromArgb(255, 157, 195)
                : Color.FromArgb(225, 205, 240);

            btnAddToWishlist.BackColor = wishlistButtonColor;
            btnAddToWishlist.Invalidate();
        }

        private void btnAddToWishlist_Click(object sender, EventArgs e)
        {
            try
            {
                GameRepository repository = new GameRepository();

                if (repository.IsGameInFavorites(
                    currentUserId,
                    currentGame.GameId))
                {
                    repository.RemoveFromFavorites(
                        currentUserId,
                        currentGame.GameId);

                    MessageBox.Show("Game removed from your wishlist.");
                }
                else
                {
                    repository.AddToFavorites(
                        currentUserId,
                        currentGame.GameId);

                    MessageBox.Show("Game added to your wishlist.");
                }

                UpdateWishlistButton();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred:\n" + ex.Message,
                    "Wishlist Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnBuyGame_Click(object sender, EventArgs e)
        {
            btnBuyGame.Enabled = false;

            try
            {
                DialogResult result = MessageBox.Show(
                    $"Do you want to purchase {currentGame.GameName} for {FormatGamePrice()}?",
                    "Confirm Purchase",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                {
                    UpdatePurchaseButton();
                    return;
                }

                GameRepository repository = new GameRepository();

                repository.PurchaseGame(
                    currentUserId,
                    currentGame.GameId);

                MessageBox.Show(
                    "Game purchased successfully and added to your library!",
                    "Purchase Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                UpdatePurchaseButton();
                LoadRatingSystem();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Purchase Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                UpdatePurchaseButton();
            }
        }

        private void UpdatePurchaseButton()
        {
            GameRepository repository = new GameRepository();

            isGameOwned = repository.IsGameOwned(
                currentUserId,
                currentGame.GameId);

            if (isGameOwned)
            {
                btnBuyGame.Text = "✓  IN LIBRARY";
                btnBuyGame.Enabled = false;
                buyHoverTarget = false;
                buyHoverProgress = 0f;
                buyHoverTimer?.Stop();
                btnBuyGame.ForeColor = Color.FromArgb(220, 255, 235);
            }
            else
            {
                btnBuyGame.Text = "BUY NOW  →";
                btnBuyGame.Enabled = true;
                btnBuyGame.ForeColor = Color.White;
            }

            btnBuyGame.Invalidate();
        }

        private void LoadRatingSystem()
        {
            GameRepository repository = new GameRepository();

            canRateGame = repository.CanUserRateGame(
                currentUserId,
                currentGame.GameId);

            int? userRating = repository.GetUserGameRating(
                currentUserId,
                currentGame.GameId);

            selectedRating = userRating ?? 0;

            CreateRatingStars();
            UpdateRatingDisplay();
        }

        private void CreateRatingStars()
        {
            flpRatingStars.Controls.Clear();
            ratingStars.Clear();

            for (int i = 1; i <= 5; i++)
            {
                int ratingValue = i;

                Label star = new Label
                {
                    Text = "★",
                    Font = new Font("Segoe UI Symbol", 22F, FontStyle.Regular),
                    Size = new Size(40, 45),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.FromArgb(100, 90, 105),
                    BackColor = Color.Transparent,
                    Padding = new Padding(0),
                    Margin = new Padding(0),
                    Cursor = canRateGame ? Cursors.Hand : Cursors.Default
                };

                star.Click += (s, e) =>
                {
                    if (canRateGame)
                        SaveRating(ratingValue);
                };

                ratingToolTip.SetToolTip(
                    star,
                    canRateGame
                        ? $"Rate {ratingValue} out of 5"
                        : "Purchase this game to rate it");

                ratingStars.Add(star);
                flpRatingStars.Controls.Add(star);
            }

            UpdateStarColors();
        }

        private void UpdateStarColors()
        {
            for (int i = 0; i < ratingStars.Count; i++)
            {
                ratingStars[i].ForeColor = i + 1 <= selectedRating
                    ? Color.FromArgb(232, 185, 79)
                    : Color.FromArgb(100, 90, 105);
            }
        }

        private void SaveRating(int rating)
        {
            try
            {
                GameRepository repository = new GameRepository();

                repository.SaveGameRating(
                    currentUserId,
                    currentGame.GameId,
                    rating);

                selectedRating = rating;

                UpdateStarColors();
                UpdateRatingDisplay();

                MessageBox.Show(
                    "Your rating has been saved successfully!",
                    "Rating Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Rating Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                LoadRatingSystem();
            }
        }

        private string FormatGamePrice()
        {
            return currentGame.Price == 0
                ? "Free"
                : "$" + currentGame.Price.ToString("0.00");
        }

        private void UpdateRatingDisplay()
        {
            GameRepository repository = new GameRepository();

            var summary = repository.GetGameRatingSummary(
                currentGame.GameId);

            if (summary.RatingCount == 0)
            {
                lblRatingAverage.Text = "No ratings";
                lblRatingCount.Text = "0 ratings";
            }
            else
            {
                lblRatingAverage.Text =
                    "★ " + summary.AverageRating.ToString("0.0") + " / 5";

                lblRatingCount.Text = summary.RatingCount == 1
                    ? "1 rating"
                    : summary.RatingCount + " ratings";
            }

            UpdateStarColors();
        }

        private void pnlDetailsHeader_Paint(object sender, PaintEventArgs e)
        {
        }

        
    }

    internal static class GraphicsExtensions
    {
        public static void FillRoundedRectangle(
            this Graphics graphics,
            Brush brush,
            Rectangle bounds,
            int radius)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                int diameter = radius * 2;

                path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();

                graphics.FillPath(brush, path);
            }
        }
    }
}
