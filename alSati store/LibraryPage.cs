
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace alSati_store
{
    public partial class LibraryPage : UserControl
    {
        private readonly int currentUserId;
        private readonly GameRepository repository = new GameRepository();
        private List<Game> libraryGames = new List<Game>();

        private bool isUpdatingLayout;
        public event EventHandler LogoutRequested;

        private readonly Color cardColor = Color.FromArgb(27, 20, 36);
        private readonly Color cardHoverColor = Color.FromArgb(38, 28, 52);
        private readonly Color cardBorderColor = Color.FromArgb(52, 39, 68);
        private readonly Color cardHoverBorderColor = Color.FromArgb(215, 72, 134);
        private readonly Color accentColor = Color.FromArgb(215, 72, 134);

        public LibraryPage(int userId, string displayName)
        {
            InitializeComponent();

            currentUserId = userId;

            lblLibraryUserName.Text = string.IsNullOrWhiteSpace(displayName)
                ? "Player"
                : displayName;

            txtLibrarySearch.TextChanged += txtLibrarySearch_TextChanged;
            flpLibraryGames.SizeChanged += flpLibraryGames_SizeChanged;

            EnableDoubleBuffer(flpLibraryGames);

            LoadLibraryGames();

            btnLibraryLogout.Click += (s, e) =>
                LogoutRequested?.Invoke(this, EventArgs.Empty);

            HiddenScrollFlowLayoutPanel.HideScrollBars(flpLibraryGames);
        }

        private void LoadLibraryGames()
        {
            try
            {
                libraryGames = repository.GetLibraryGames(currentUserId);
                DisplayGames(libraryGames);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Library Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        public void RefreshData()
        {
            LoadLibraryGames();
        }

        private int GetGameCardWidth()
        {
            int availableWidth = flpLibraryGames.ClientSize.Width - 25;
            int gap = 16;
            int minimumCardWidth = 350;

            int columns = Math.Clamp(
                (availableWidth + gap) / (minimumCardWidth + gap),
                1,
                8);

            return Math.Max(
                minimumCardWidth,
                (availableWidth - columns * gap) / columns);
        }

        private void DisplayGames(List<Game> games)
        {
            if (isUpdatingLayout)
                return;

            isUpdatingLayout = true;

            try
            {
                flpLibraryGames.SuspendLayout();

                ClearGameCards();

                if (games.Count == 0)
                {
                    bool libraryIsEmpty =
                        string.IsNullOrWhiteSpace(txtLibrarySearch.Text);

                    Label lblEmpty = new Label
                    {
                        Text = libraryIsEmpty
                            ? "Your library is empty. Purchase games to see them here!"
                            : "No games found matching your search.",

                        ForeColor = Color.LightGray,
                        Font = new Font("Segoe UI", 12F),
                        AutoSize = true,
                        Margin = new Padding(20)
                    };

                    flpLibraryGames.Controls.Add(lblEmpty);
                    return;
                }

                foreach (Game game in games)
                {
                    flpLibraryGames.Controls.Add(CreateGameCard(game));
                }
            }
            finally
            {
                flpLibraryGames.ResumeLayout(true);
                isUpdatingLayout = false;

                HiddenScrollFlowLayoutPanel.HideScrollBars(flpLibraryGames);
            }
        }

        private void ClearGameCards()
        {
            foreach (Control control in flpLibraryGames.Controls)
            {
                control.Dispose();
            }

            flpLibraryGames.Controls.Clear();
        }

        private Panel CreateGameCard(Game game)
        {
            int cardWidth = GetGameCardWidth();
            int imageHeight = (int)(cardWidth * 0.95);

            Panel card = new Panel
            {
                Size = new Size(cardWidth, imageHeight + 100),
                BackColor = cardColor,
                Margin = new Padding(8),
                Cursor = Cursors.Hand
            };

            EnableDoubleBuffer(card);

            ApplyRoundedRegion(card, 14);

            float hoverProgress = 0f;
            bool isHovered = false;

            System.Windows.Forms.Timer hoverTimer =
                new System.Windows.Forms.Timer
                {
                    Interval = 16
                };

            PictureBox cover = new PictureBox
            {
                Size = new Size(cardWidth, imageHeight),
                Location = new Point(0, 0),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.FromArgb(48, 38, 58),
                Cursor = Cursors.Hand
            };

            string imagePath = game.CoverImage;

            if (!string.IsNullOrWhiteSpace(imagePath))
            {
                try
                {
                    string fullImagePath = Path.IsPathRooted(imagePath)
                        ? imagePath
                        : Path.Combine(Application.StartupPath, imagePath);

                    if (File.Exists(fullImagePath))
                    {
                        using (Image image = Image.FromFile(fullImagePath))
                        {
                            cover.Image = new Bitmap(image);
                        }
                    }
                    else if (Uri.TryCreate(
                        imagePath,
                        UriKind.Absolute,
                        out Uri imageUri)
                        && (imageUri.Scheme == "http"
                            || imageUri.Scheme == "https"))
                    {
                        cover.LoadAsync(imagePath);
                    }
                }
                catch
                {
                }
            }

            Label title = new Label
            {
                Text = game.GameName,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(10, imageHeight + 5),
                Size = new Size(cardWidth - 20, 35),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };

            Label status = new Label
            {
                Text = "Owned",
                ForeColor = Color.FromArgb(170, 130, 255),
                Font = new Font("Segoe UI", 9F),
                Location = new Point(10, imageHeight + 45),
                Size = new Size(cardWidth - 20, 25),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };

            card.Controls.Add(cover);
            card.Controls.Add(title);
            card.Controls.Add(status);

            void UpdateHoverState(bool hovered)
            {
                isHovered = hovered;

                if (!hoverTimer.Enabled)
                    hoverTimer.Start();
            }

            void HandleMouseEnter(object sender, EventArgs e)
            {
                UpdateHoverState(true);
            }

            void HandleMouseLeave(object sender, EventArgs e)
            {
                Point cursorPosition = card.PointToClient(Cursor.Position);

                if (!card.ClientRectangle.Contains(cursorPosition))
                {
                    UpdateHoverState(false);
                }
            }

            hoverTimer.Tick += (s, e) =>
            {
                float target = isHovered ? 1f : 0f;

                if (Math.Abs(target - hoverProgress) < 0.08f)
                {
                    hoverProgress = target;
                    hoverTimer.Stop();
                }
                else
                {
                    hoverProgress += (target - hoverProgress) * 0.28f;
                }

                card.Invalidate();
                cover.Invalidate();
            };

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (GraphicsPath path = CreateRoundedPath(
                    card.ClientRectangle,
                    14))
                {
                    using (SolidBrush backgroundBrush = new SolidBrush(
                        BlendColors(cardColor, cardHoverColor, hoverProgress)))
                    {
                        e.Graphics.FillPath(backgroundBrush, path);
                    }

                    if (hoverProgress > 0)
                    {
                        using (LinearGradientBrush glowBrush =
                            new LinearGradientBrush(
                                card.ClientRectangle,
                                Color.FromArgb(
                                    (int)(hoverProgress * 36),
                                    accentColor),
                                Color.FromArgb(
                                    (int)(hoverProgress * 12),
                                    accentColor),
                                LinearGradientMode.Vertical))
                        {
                            e.Graphics.FillPath(glowBrush, path);
                        }
                    }

                    Color borderColor = BlendColors(
                        cardBorderColor,
                        cardHoverBorderColor,
                        hoverProgress);

                    using (Pen borderPen = new Pen(
                        borderColor,
                        1.1f + hoverProgress * 0.9f))
                    {
                        e.Graphics.DrawPath(borderPen, path);
                    }
                }
            };

            cover.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle gradientBounds = new Rectangle(
                    0,
                    Math.Max(0, cover.Height - 44),
                    cover.Width,
                    44);

                using (LinearGradientBrush gradientBrush =
                    new LinearGradientBrush(
                        gradientBounds,
                        Color.FromArgb(0, cardColor),
                        Color.FromArgb(225, cardColor),
                        LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(
                        gradientBrush,
                        gradientBounds);
                }

                if (hoverProgress > 0)
                {
                    Color hoverBorder = Color.FromArgb(
                        (int)(hoverProgress * 230),
                        accentColor);

                    using (Pen hoverPen = new Pen(
                        hoverBorder,
                        1.5f + hoverProgress * 0.5f))
                    {
                        e.Graphics.DrawLine(
                            hoverPen,
                            1,
                            1,
                            cover.Width - 2,
                            1);

                        e.Graphics.DrawLine(
                            hoverPen,
                            1,
                            1,
                            1,
                            cover.Height - 1);

                        e.Graphics.DrawLine(
                            hoverPen,
                            cover.Width - 2,
                            1,
                            cover.Width - 2,
                            cover.Height - 1);
                    }
                }
            };

            card.MouseEnter += HandleMouseEnter;
            card.MouseLeave += HandleMouseLeave;

            cover.MouseEnter += HandleMouseEnter;
            cover.MouseLeave += HandleMouseLeave;

            title.MouseEnter += HandleMouseEnter;
            title.MouseLeave += HandleMouseLeave;

            status.MouseEnter += HandleMouseEnter;
            status.MouseLeave += HandleMouseLeave;

            card.Click += (s, e) => OpenGame(game);
            cover.Click += (s, e) => OpenGame(game);
            title.Click += (s, e) => OpenGame(game);
            status.Click += (s, e) => OpenGame(game);

            card.Disposed += (s, e) =>
            {
                hoverTimer.Stop();
                hoverTimer.Dispose();

                if (cover.Image != null)
                {
                    cover.Image.Dispose();
                    cover.Image = null;
                }
            };

            return card;
        }

        private void flpLibraryGames_SizeChanged(object sender, EventArgs e)
        {
            if (libraryGames.Count == 0)
                return;

            string searchText = txtLibrarySearch.Text.Trim();

            List<Game> gamesToDisplay = string.IsNullOrWhiteSpace(searchText)
                ? libraryGames
                : libraryGames.FindAll(game =>
                    !string.IsNullOrWhiteSpace(game.GameName) &&
                    game.GameName.IndexOf(
                        searchText,
                        StringComparison.OrdinalIgnoreCase) >= 0);

            DisplayGames(gamesToDisplay);
        }

        private void OpenGame(Game game)
        {
            if (FindForm() is MainForm mainForm)
            {
                mainForm.OpenGameDetails(game);
            }
        }

        private void txtLibrarySearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtLibrarySearch.Text.Trim();

            List<Game> filteredGames = libraryGames.FindAll(game =>
                !string.IsNullOrWhiteSpace(game.GameName) &&
                game.GameName.IndexOf(
                    searchText,
                    StringComparison.OrdinalIgnoreCase) >= 0);

            DisplayGames(filteredGames);
        }

        private void EnableDoubleBuffer(Control control)
        {
            typeof(Control)
                .GetProperty(
                    "DoubleBuffered",
                    BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(control, true, null);
        }

        private void ApplyRoundedRegion(Control control, int radius)
        {
            using (GraphicsPath path = CreateRoundedPath(
                new Rectangle(0, 0, control.Width, control.Height),
                radius))
            {
                control.Region = new Region(path);
            }
        }

        private GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            int diameter = radius * 2;

            path.AddArc(
                bounds.X,
                bounds.Y,
                diameter,
                diameter,
                180,
                90);

            path.AddArc(
                bounds.Right - diameter,
                bounds.Y,
                diameter,
                diameter,
                270,
                90);

            path.AddArc(
                bounds.Right - diameter,
                bounds.Bottom - diameter,
                diameter,
                diameter,
                0,
                90);

            path.AddArc(
                bounds.X,
                bounds.Bottom - diameter,
                diameter,
                diameter,
                90,
                90);

            path.CloseFigure();

            return path;
        }

        private Color BlendColors(Color first, Color second, float amount)
        {
            amount = Math.Clamp(amount, 0f, 1f);

            return Color.FromArgb(
                (int)(first.A + (second.A - first.A) * amount),
                (int)(first.R + (second.R - first.R) * amount),
                (int)(first.G + (second.G - first.G) * amount),
                (int)(first.B + (second.B - first.B) * amount));
        }
    }
}
