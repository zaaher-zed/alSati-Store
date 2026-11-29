
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace alSati_store
{
    public partial class WishlistPage : UserControl
    {
        private readonly int currentUserId;
        private readonly GameRepository repository = new GameRepository();

        private readonly Color cardColor = Color.FromArgb(27, 20, 36);
        private readonly Color cardHoverColor = Color.FromArgb(38, 28, 52);
        private readonly Color cardBorderColor = Color.FromArgb(52, 39, 68);
        private readonly Color cardHoverBorderColor = Color.FromArgb(215, 72, 134);
        private readonly Color accentColor = Color.FromArgb(215, 72, 134);

        private List<Game> favoriteGames = new List<Game>();
        private bool isUpdatingLayout;

        public event EventHandler LogoutRequested;

        public WishlistPage(int userId, string displayName)
        {
            InitializeComponent();

            currentUserId = userId;

            lblWishlistUserName.Text = string.IsNullOrWhiteSpace(displayName)
                ? "Player"
                : displayName;

            txtWishlistSearch.TextChanged += txtWishlistSearch_TextChanged;
            flpWishlistGames.SizeChanged += flpWishlistGames_SizeChanged;

            LoadFavoriteGames();

            btnWishlistLogout.Click += (s, e) =>
                LogoutRequested?.Invoke(this, EventArgs.Empty);

            HiddenScrollFlowLayoutPanel.HideScrollBars(flpWishlistGames);
        }

        private void LoadFavoriteGames()
        {
            try
            {
                favoriteGames = repository.GetFavoriteGames(currentUserId);
                ApplySearch();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء تحميل قائمة الأمنيات:\n" + ex.Message,
                    "Wishlist Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        public void RefreshData()
        {
            LoadFavoriteGames();
        }

        private int GetGameCardWidth()
        {
            int availableWidth = flpWishlistGames.ClientSize.Width - 25;
            int gap = 16;
            int minimumCardWidth = 350;

            int columns = Math.Clamp(
                (availableWidth + gap) / (minimumCardWidth + gap),
                1,
                8
            );

            return Math.Max(
                minimumCardWidth,
                (availableWidth - columns * gap) / columns
            );
        }

        private void ApplySearch()
        {
            string searchText = txtWishlistSearch.Text.Trim();

            List<Game> filteredGames = favoriteGames.FindAll(game =>
                !string.IsNullOrWhiteSpace(game.GameName) &&
                game.GameName.IndexOf(
                    searchText,
                    StringComparison.OrdinalIgnoreCase) >= 0
            );

            DisplayGames(filteredGames);
        }

        private void DisplayGames(List<Game> games)
        {
            if (isUpdatingLayout)
                return;

            isUpdatingLayout = true;

            try
            {
                flpWishlistGames.SuspendLayout();
                flpWishlistGames.Controls.Clear();

                if (games.Count == 0)
                {
                    bool wishlistIsEmpty = favoriteGames.Count == 0;

                    Label emptyMessage = new Label
                    {
                        Text = wishlistIsEmpty
                            ? "Your wishlist is empty."
                            : "No games found matching your search.",
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 12, FontStyle.Bold),
                        AutoSize = true,
                        Margin = new Padding(20)
                    };

                    flpWishlistGames.Controls.Add(emptyMessage);
                    return;
                }

                foreach (Game game in games)
                {
                    flpWishlistGames.Controls.Add(CreateGameCard(game));
                }
            }
            finally
            {
                flpWishlistGames.ResumeLayout(true);
                isUpdatingLayout = false;

                HiddenScrollFlowLayoutPanel.HideScrollBars(flpWishlistGames);
            }
        }

        private Panel CreateGameCard(Game game)
        {
            int cardWidth = GetGameCardWidth();
            int imageHeight = (int)(cardWidth * 0.95);

            Panel card = new Panel
            {
                Size = new Size(cardWidth, imageHeight + 155),
                BackColor = cardColor,
                Margin = new Padding(8),
                Cursor = Cursors.Hand
            };

            EnableDoubleBuffer(card);
            ApplyRoundedRegion(card, 14);

            PictureBox cover = new PictureBox
            {
                Location = new Point(0, 0),
                Size = new Size(cardWidth, imageHeight),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.FromArgb(22, 16, 30),
                Cursor = Cursors.Hand
            };

            EnableDoubleBuffer(cover);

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
                        using (Image originalImage = Image.FromFile(fullImagePath))
                        {
                            cover.Image = new Bitmap(originalImage);
                        }
                    }
                    else if (Uri.TryCreate(
                        imagePath,
                        UriKind.Absolute,
                        out Uri imageUri)
                        && (imageUri.Scheme == "http" || imageUri.Scheme == "https"))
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
                Location = new Point(12, imageHeight + 8),
                Size = new Size(cardWidth - 24, 38),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };

            string ratingText = game.RatingCount > 0
                ? $"★ {game.AverageRating:0.0} ({game.RatingCount} reviews)"
                : "★ No reviews yet";

            Label rating = new Label
            {
                Text = ratingText,
                Location = new Point(12, imageHeight + 49),
                Size = new Size(cardWidth - 24, 28),
                ForeColor = Color.FromArgb(245, 197, 66),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.Transparent
            };

            Label price = new Label
            {
                Text = game.Price == 0
                    ? "Free"
                    : "$" + game.Price.ToString("0.00"),
                Location = new Point(12, imageHeight + 80),
                Size = new Size(cardWidth - 24, 28),
                ForeColor = Color.FromArgb(190, 150, 255),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.Transparent
            };

            Button btnRemove = new Button
            {
                Text = "Remove from Wishlist",
                Location = new Point(12, imageHeight + 115),
                Size = new Size(cardWidth - 24, 35),
                BackColor = Color.FromArgb(105, 65, 160),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(130, 80, 190);

            float hoverProgress = 0f;
            bool isHovered = false;

            System.Windows.Forms.Timer hoverTimer =
                new System.Windows.Forms.Timer
                {
                    Interval = 16
                };

            hoverTimer.Tick += (sender, e) =>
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

                card.BackColor = BlendColors(
                    cardColor,
                    cardHoverColor,
                    hoverProgress
                );

                card.Invalidate();
                cover.Invalidate();
            };

            card.Paint += (sender, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                if (hoverProgress > 0.01f)
                {
                    using (LinearGradientBrush sheen = new LinearGradientBrush(
                        card.ClientRectangle,
                        Color.FromArgb(
                            (int)(hoverProgress * 36),
                            accentColor),
                        Color.FromArgb(
                            (int)(hoverProgress * 12),
                            accentColor),
                        LinearGradientMode.Vertical))
                    {
                        e.Graphics.FillRectangle(
                            sheen,
                            card.ClientRectangle
                        );
                    }
                }

                Color borderColor = BlendColors(
                    cardBorderColor,
                    cardHoverBorderColor,
                    hoverProgress
                );

                float borderWidth = 1.1f + hoverProgress * 0.9f;

                using (Pen borderPen = new Pen(borderColor, borderWidth))
                using (GraphicsPath borderPath = CreateRoundedPath(
                    new RectangleF(
                        borderWidth / 2,
                        borderWidth / 2,
                        card.Width - borderWidth,
                        card.Height - borderWidth
                    ),
                    14))
                {
                    e.Graphics.DrawPath(borderPen, borderPath);
                }
            };

            cover.Paint += (sender, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int fadeHeight = 44;

                Rectangle fadeRectangle = new Rectangle(
                    0,
                    cover.Height - fadeHeight,
                    cover.Width,
                    fadeHeight
                );

                using (LinearGradientBrush fadeBrush = new LinearGradientBrush(
                    fadeRectangle,
                    Color.FromArgb(0, card.BackColor),
                    Color.FromArgb(225, card.BackColor),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(fadeBrush, fadeRectangle);
                }

                if (hoverProgress > 0.01f)
                {
                    using (SolidBrush tintBrush = new SolidBrush(
                        Color.FromArgb(
                            (int)(hoverProgress * 26),
                            accentColor)))
                    {
                        e.Graphics.FillRectangle(
                            tintBrush,
                            cover.ClientRectangle
                        );
                    }
                }
                if (hoverProgress > 0.01f)
                {
                    using (Pen coverBorderPen = new Pen(
                        Color.FromArgb(
                            (int)(hoverProgress * 255),
                            cardHoverBorderColor),
                        1.1f + hoverProgress * 0.9f))
                    {
                        e.Graphics.DrawLine(
                            coverBorderPen,
                            1,
                            1,
                            cover.Width - 2,
                            1
                        );

                        e.Graphics.DrawLine(
                            coverBorderPen,
                            1,
                            1,
                            1,
                            cover.Height - 2
                        );

                        e.Graphics.DrawLine(
                            coverBorderPen,
                            cover.Width - 2,
                            1,
                            cover.Width - 2,
                            cover.Height - 2
                        );
                    }
                }
            };

            EventHandler startHover = (sender, e) =>
            {
                if (!isHovered)
                {
                    isHovered = true;
                    hoverTimer.Start();
                }
            };

            EventHandler stopHover = (sender, e) =>
            {
                Point cursorPosition = card.PointToClient(Cursor.Position);

                if (!card.ClientRectangle.Contains(cursorPosition))
                {
                    isHovered = false;
                    hoverTimer.Start();
                }
            };

            Control[] hoverControls =
            {
                card,
                cover,
                title,
                rating,
                price,
                btnRemove
            };

            foreach (Control control in hoverControls)
            {
                control.MouseEnter += startHover;
                control.MouseLeave += stopHover;
            }

            card.Click += (sender, e) =>
            {
                if (FindForm() is MainForm mainForm)
                {
                    mainForm.OpenGameDetails(game);
                }
            };

            cover.Click += (sender, e) =>
            {
                if (FindForm() is MainForm mainForm)
                {
                    mainForm.OpenGameDetails(game);
                }
            };

            title.Click += (sender, e) =>
            {
                if (FindForm() is MainForm mainForm)
                {
                    mainForm.OpenGameDetails(game);
                }
            };

            rating.Click += (sender, e) =>
            {
                if (FindForm() is MainForm mainForm)
                {
                    mainForm.OpenGameDetails(game);
                }
            };

            price.Click += (sender, e) =>
            {
                if (FindForm() is MainForm mainForm)
                {
                    mainForm.OpenGameDetails(game);
                }
            };

            btnRemove.Click += (sender, e) =>
            {
                try
                {
                    repository.RemoveFromFavorites(
                        currentUserId,
                        game.GameId
                    );

                    favoriteGames.RemoveAll(
                        item => item.GameId == game.GameId
                    );

                    if (cover.Image != null)
                    {
                        cover.Image.Dispose();
                        cover.Image = null;
                    }

                    ApplySearch();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "حدث خطأ أثناء إزالة اللعبة:\n" + ex.Message,
                        "Wishlist Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            };

            card.Controls.Add(cover);
            card.Controls.Add(title);
            card.Controls.Add(rating);
            card.Controls.Add(price);
            card.Controls.Add(btnRemove);

            card.Disposed += (sender, e) =>
            {
                hoverTimer.Stop();
                hoverTimer.Dispose();
            };

            return card;
        }

        private void EnableDoubleBuffer(Control control)
        {
            typeof(Control)
                .GetProperty(
                    "DoubleBuffered",
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(control, true, null);
        }

        private GraphicsPath CreateRoundedPath(RectangleF rectangle, float radius)
        {
            float diameter = radius * 2;

            GraphicsPath path = new GraphicsPath();

            path.AddArc(
                rectangle.X,
                rectangle.Y,
                diameter,
                diameter,
                180,
                90
            );

            path.AddArc(
                rectangle.Right - diameter,
                rectangle.Y,
                diameter,
                diameter,
                270,
                90
            );

            path.AddArc(
                rectangle.Right - diameter,
                rectangle.Bottom - diameter,
                diameter,
                diameter,
                0,
                90
            );

            path.AddArc(
                rectangle.X,
                rectangle.Bottom - diameter,
                diameter,
                diameter,
                90,
                90
            );

            path.CloseFigure();

            return path;
        }

        private void ApplyRoundedRegion(Control control, int radius)
        {
            using (GraphicsPath path = CreateRoundedPath(
                new RectangleF(0, 0, control.Width, control.Height),
                radius))
            {
                control.Region = new Region(path);
            }
        }

        private Color BlendColors(Color first, Color second, float amount)
        {
            amount = Math.Clamp(amount, 0f, 1f);

            return Color.FromArgb(
                (int)(first.A + (second.A - first.A) * amount),
                (int)(first.R + (second.R - first.R) * amount),
                (int)(first.G + (second.G - first.G) * amount),
                (int)(first.B + (second.B - first.B) * amount)
            );
        }

        private void flpWishlistGames_SizeChanged(object sender, EventArgs e)
        {
            if (favoriteGames.Count > 0)
                ApplySearch();
        }

        private void txtWishlistSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }
    }
}
