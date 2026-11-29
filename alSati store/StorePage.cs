
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace alSati_store
{
    public partial class StorePage : UserControl
    {
        public event EventHandler LogoutRequested;

        private List<Game> allGames = new List<Game>();
        private List<Game> currentGames = new List<Game>();

        private GameRepository repository;
        private string selectedCategory = null;
        private bool isUpdatingLayout;

        private int loadVersion = 0;
        private int categoryRequestVersion = 0;

        private readonly Color cardColor = Color.FromArgb(27, 20, 36);
        private readonly Color cardHoverColor = Color.FromArgb(38, 28, 52);
        private readonly Color cardBorderColor = Color.FromArgb(52, 39, 68);
        private readonly Color cardHoverBorderColor = Color.FromArgb(215, 72, 134);
        private readonly Color accentColor = Color.FromArgb(215, 72, 134);

        public StorePage(string displayName)
        {
            InitializeComponent();

            AutoScroll = false;
            flpStoreGames.AutoScroll = true;
            flpStoreGames.WrapContents = true;

            lblStoreUserName.Text = string.IsNullOrWhiteSpace(displayName)
                ? "Player"
                : displayName;

            btnStoreLogout.Click += (s, e) =>
                LogoutRequested?.Invoke(this, EventArgs.Empty);

            pnlStoreHeader.SizeChanged += pnlStoreHeader_SizeChanged;
            flpStoreGames.SizeChanged += flpStoreGames_SizeChanged;

            PositionHeaderControls();

            repository = new GameRepository();

            cmbStoreSort.Items.Clear();

            cmbStoreSort.Items.AddRange(new object[]
            {
                "Default",
                "Name: A to Z",
                "Name: Z to A",
                "Price: Low to High",
                "Price: High to Low",
                "Release Date: Newest",
                "Release Date: Oldest",
                "Rating: Highest"
            });

            cmbStoreSort.SelectedIndex = 0;

            txtStoreSearch.TextChanged += txtStoreSearch_TextChanged;

            _ = LoadStoreDataAsync();
        }
        public void RefreshData()
        {
            _ = LoadStoreDataAsync();
        }

        private async Task LoadStoreDataAsync()
        {
            int currentVersion = ++loadVersion;

            try
            {
                var gamesTask = repository.GetAllGamesAsync();
                var categoriesTask = repository.GetAllCategoriesAsync();

                await Task.WhenAll(gamesTask, categoriesTask);

                // تجاهل نتيجة تحميل قديمة.
                if (currentVersion != loadVersion ||
                    IsDisposed || Disposing)
                {
                    return;
                }

                allGames = await gamesTask;
                currentGames = allGames;

                categoryRequestVersion++;

                UpdateCategoriesUI(await categoriesTask);

                selectedCategory = null;
                lblAllGamesTitle.Text = "All Games";

                UpdateCategoryButtons();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                if (currentVersion != loadVersion ||
                    IsDisposed || Disposing)
                {
                    return;
                }

                MessageBox.Show(
                    "حدث خطأ أثناء تحميل بيانات المتجر:\n" + ex.Message,
                    "Store Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void DisposeControlImages(Control control)
        {
            if (control == null || control.IsDisposed)
                return;

            if (control is PictureBox pictureBox)
            {
                Image image = pictureBox.Image;
                pictureBox.Image = null;
                image?.Dispose();
            }

            foreach (Control child in control.Controls)
            {
                DisposeControlImages(child);
            }
        }

        private void PositionHeaderControls()
        {
            int headerWidth = pnlStoreHeader.ClientSize.Width;

            pnlStoreUser.Location = new Point(
                headerWidth - pnlStoreUser.Width - 20,
                11
            );

            btnStoreLogout.Location = new Point(
                pnlStoreUser.Left - btnStoreLogout.Width - 15,
                11
            );
        }

        private void pnlStoreHeader_SizeChanged(object sender, EventArgs e)
        {
            PositionHeaderControls();
        }

        private void UpdateCategoriesUI(List<string> categories)
        {
            flpStoreCategories.SuspendLayout();

            try
            {
                // إزالة التصنيفات القديمة والتخلص من أزرارها.
                while (flpStoreCategories.Controls.Count > 0)
                {
                    Control control = flpStoreCategories.Controls[0];

                    flpStoreCategories.Controls.RemoveAt(0);

                    // نحتفظ بزر All Games لأنه موجود أصلًا في الصفحة.
                    if (control != btnAllGames)
                        control.Dispose();
                }

                btnAllGames.Text = "All Games";
                btnAllGames.AutoSize = false;
                btnAllGames.Size = new Size(110, 35);
                btnAllGames.Margin = new Padding(5);

                // منع تكرار تسجيل الحدث.
                btnAllGames.Click -= btnAllGames_Click;
                btnAllGames.Click += btnAllGames_Click;

                flpStoreCategories.Controls.Add(btnAllGames);

                foreach (string category in categories)
                {
                    if (string.IsNullOrWhiteSpace(category))
                        continue;

                    Button categoryButton = new Button
                    {
                        Text = category,
                        Size = new Size(110, 35),
                        AutoSize = false,
                        FlatStyle = FlatStyle.Flat,
                        BackColor = Color.FromArgb(35, 29, 43),
                        ForeColor = Color.FromArgb(220, 215, 230),
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        Cursor = Cursors.Hand,
                        Margin = new Padding(5),
                        Tag = category
                    };

                    categoryButton.FlatAppearance.BorderSize = 0;
                    categoryButton.Click += CategoryButton_Click;

                    flpStoreCategories.Controls.Add(categoryButton);
                }

                UpdateCategoryButtons();
            }
            finally
            {
                flpStoreCategories.ResumeLayout(true);
            }
        }

        private void btnAllGames_Click(object sender, EventArgs e)
        {
            categoryRequestVersion++;
            selectedCategory = null;
            currentGames = allGames;

            lblAllGamesTitle.Text = "All Games";

            UpdateCategoryButtons();
            ApplyFilters();
        }

        private async void CategoryButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;

            if (clickedButton?.Tag is not string categoryName)
                return;

            int currentRequest = ++categoryRequestVersion;

            try
            {
                List<Game> categoryGames =
                    await repository.GetGamesByCategoryAsync(categoryName);

                // تجاهل النتائج القديمة إذا اختار المستخدم تصنيفًا آخر.
                if (currentRequest != categoryRequestVersion ||
                    IsDisposed || Disposing)
                {
                    return;
                }

                selectedCategory = categoryName;
                currentGames = categoryGames ?? new List<Game>();

                lblAllGamesTitle.Text = categoryName;

                UpdateCategoryButtons();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                if (currentRequest != categoryRequestVersion ||
                    IsDisposed || Disposing)
                {
                    return;
                }

                MessageBox.Show(
                    "حدث خطأ أثناء تحميل ألعاب هذا التصنيف:\n" + ex.Message,
                    "Category Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void UpdateCategoryButtons()
        {
            foreach (Control control in flpStoreCategories.Controls)
            {
                if (control is Button button)
                {
                    bool isSelected;

                    if (button == btnAllGames)
                    {
                        isSelected = selectedCategory == null;
                    }
                    else
                    {
                        isSelected =
                            button.Tag != null &&
                            button.Tag.ToString() == selectedCategory;
                    }

                    button.BackColor = isSelected
                        ? Color.FromArgb(105, 65, 160)
                        : Color.FromArgb(35, 29, 43);

                    button.ForeColor = Color.White;
                }
            }
        }


        private void ApplyFilters()
        {
            if (currentGames == null)
                return;

            string searchText = txtStoreSearch.Text.Trim();

            IEnumerable<Game> filteredGames = currentGames
                .Where(game => game != null);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filteredGames = filteredGames.Where(game =>
                    !string.IsNullOrWhiteSpace(game.GameName) &&
                    game.GameName.Contains(
                        searchText,
                        StringComparison.OrdinalIgnoreCase
                    ));
            }

            switch (cmbStoreSort.SelectedItem?.ToString())
            {
                case "Name: A to Z":
                    filteredGames = filteredGames
                        .OrderBy(game => game.GameName, StringComparer.OrdinalIgnoreCase);
                    break;

                case "Name: Z to A":
                    filteredGames = filteredGames
                        .OrderByDescending(game => game.GameName, StringComparer.OrdinalIgnoreCase);
                    break;

                case "Price: Low to High":
                    filteredGames = filteredGames
                        .OrderBy(game => game.Price);
                    break;

                case "Price: High to Low":
                    filteredGames = filteredGames
                        .OrderByDescending(game => game.Price);
                    break;

                case "Release Date: Newest":
                    filteredGames = filteredGames
                        .OrderByDescending(game => game.ReleaseDate.HasValue)
                        .ThenByDescending(game => game.ReleaseDate);
                    break;

                case "Release Date: Oldest":
                    filteredGames = filteredGames
                        .OrderByDescending(game => game.ReleaseDate.HasValue)
                        .ThenBy(game => game.ReleaseDate);
                    break;

                case "Rating: Highest":
                    filteredGames = filteredGames
                        .OrderByDescending(game => game.AverageRating)
                        .ThenByDescending(game => game.RatingCount);
                    break;
            }

            DisplayGames(filteredGames.ToList());
        }


        private int GetGameCardWidth()
        {
            int availableWidth = flpStoreGames.ClientSize.Width - 25;
            int gap = 20;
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

        private void DisplayGames(List<Game> games)
        {
            if (isUpdatingLayout || flpStoreGames.IsDisposed)
                return;

            isUpdatingLayout = true;

            try
            {
                flpStoreGames.SuspendLayout();

                // التخلص من البطاقات القديمة بدل الاكتفاء بإزالتها.
                while (flpStoreGames.Controls.Count > 0)
                {
                    Control oldControl = flpStoreGames.Controls[0];

                    flpStoreGames.Controls.RemoveAt(0);
                    DisposeControlImages(oldControl);
                    oldControl.Dispose();
                }

                flpStoreGames.AutoScroll = true;
                flpStoreGames.WrapContents = true;

                if (games == null || games.Count == 0)
                {
                    Label noResults = new Label
                    {
                        Text = "No games found.",
                        AutoSize = true,
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 12, FontStyle.Bold),
                        Margin = new Padding(15)
                    };

                    flpStoreGames.Controls.Add(noResults);
                    return;
                }

                foreach (Game game in games)
                {
                    if (game == null)
                        continue;

                    Control gameCard = CreateGameCard(game);

                    if (gameCard != null)
                        flpStoreGames.Controls.Add(gameCard);
                }
            }
            finally
            {
                flpStoreGames.ResumeLayout(true);
                isUpdatingLayout = false;
            }
        }

        private void flpStoreGames_SizeChanged(object sender, EventArgs e)
        {
            if (isUpdatingLayout || flpStoreGames.IsDisposed)
                return;

            ResizeGameCards();
        }

        private void txtStoreSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }



        private Panel CreateGameCard(Game game)
        {
            int cardWidth = GetGameCardWidth();
            int imageHeight = (int)(cardWidth * 0.86);

            Panel card = new Panel
            {
                Name = "gameCard",
                Size = new Size(cardWidth, imageHeight + 130),
                BackColor = cardColor,
                Margin = new Padding(10),
                Cursor = Cursors.Hand
            };

            EnableDoubleBuffer(card);
            ApplyRoundedRegion(card, 14);

            PictureBox cover = new PictureBox
            {
                Name = "gameCover",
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
                string fullImagePath = Path.IsPathRooted(imagePath)
                    ? imagePath
                    : Path.Combine(Application.StartupPath, imagePath);

                if (Uri.TryCreate(
                    imagePath,
                    UriKind.Absolute,
                    out Uri imageUri)
                    && (imageUri.Scheme == "http" || imageUri.Scheme == "https"))
                {
                    try
                    {
                        cover.LoadAsync(imagePath);
                    }
                    catch
                    {
                        // تجاهل فشل بدء تحميل الصورة.
                    }
                }
                else
                {
                    LoadLocalCoverAsync(cover, fullImagePath);
                }
            }

            Label title = new Label
            {
                Name = "gameTitle",
                Text = game.GameName,
                Location = new Point(10, imageHeight + 8),
                Size = new Size(cardWidth - 20, 35),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoEllipsis = true,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };

            string ratingText = game.RatingCount > 0
                ? $"★ {game.AverageRating:0.0} ({game.RatingCount} reviews)"
                : "★ No reviews yet";

            Label rating = new Label
            {
                Name = "gameRating",
                Text = ratingText,
                Location = new Point(10, imageHeight + 48),
                Size = new Size(cardWidth - 20, 25),
                ForeColor = Color.FromArgb(245, 197, 66),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };

            Label price = new Label
            {
                Name = "gamePrice",
                Text = game.Price == 0
                    ? "Free"
                    : "$" + game.Price.ToString("0.00"),
                Location = new Point(10, imageHeight + 80),
                Size = new Size(cardWidth - 20, 25),
                ForeColor = Color.FromArgb(190, 150, 255),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };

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
        price
    };

            foreach (Control control in hoverControls)
            {
                control.MouseEnter += startHover;
                control.MouseLeave += stopHover;
            }

            EventHandler openDetails = (sender, e) =>
            {
                MainForm mainForm = FindForm() as MainForm;

                if (mainForm != null)
                {
                    mainForm.OpenGameDetails(game);
                }
            };

            card.Click += openDetails;
            cover.Click += openDetails;
            title.Click += openDetails;
            rating.Click += openDetails;
            price.Click += openDetails;

            card.Controls.Add(cover);
            card.Controls.Add(title);
            card.Controls.Add(rating);
            card.Controls.Add(price);

            card.Disposed += (sender, e) =>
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

        private async void LoadLocalCoverAsync(
            PictureBox pictureBox,
            string imagePath)
        {
            Image loadedImage = null;

            try
            {
                if (!File.Exists(imagePath))
                    return;

                loadedImage = await Task.Run(() =>
                {
                    using (Image originalImage = Image.FromFile(imagePath))
                    {
                        return new Bitmap(originalImage);
                    }
                });

                if (pictureBox.IsDisposed || pictureBox.Disposing)
                {
                    loadedImage.Dispose();
                    loadedImage = null;
                    return;
                }

                Image previousImage = pictureBox.Image;

                pictureBox.Image = loadedImage;
                loadedImage = null;

                if (previousImage != null)
                    previousImage.Dispose();
            }
            catch
            {
                // تجاهل الصور المفقودة أو التالفة.
            }
            finally
            {
                if (loadedImage != null)
                    loadedImage.Dispose();
            }
        }



        private void ResizeGameCards()
        {
            if (flpStoreGames.IsDisposed || isUpdatingLayout)
                return;

            int cardWidth = GetGameCardWidth();
            int imageHeight = (int)(cardWidth * 0.86);

            flpStoreGames.SuspendLayout();

            try
            {
                foreach (Control control in flpStoreGames.Controls)
                {
                    if (control is not Panel card ||
                        card.Name != "gameCard" ||
                        card.IsDisposed)
                    {
                        continue;
                    }

                    card.SuspendLayout();

                    try
                    {
                        card.Size = new Size(
                            cardWidth,
                            imageHeight + 130
                        );

                        PictureBox cover = card.Controls
                            .OfType<PictureBox>()
                            .FirstOrDefault(c => c.Name == "gameCover");

                        Label title = card.Controls
                            .OfType<Label>()
                            .FirstOrDefault(c => c.Name == "gameTitle");

                        Label rating = card.Controls
                            .OfType<Label>()
                            .FirstOrDefault(c => c.Name == "gameRating");

                        Label price = card.Controls
                            .OfType<Label>()
                            .FirstOrDefault(c => c.Name == "gamePrice");

                        if (cover != null)
                        {
                            cover.Size = new Size(
                                cardWidth,
                                imageHeight
                            );
                        }

                        if (title != null)
                        {
                            title.Location = new Point(
                                10,
                                imageHeight + 8
                            );

                            title.Size = new Size(
                                cardWidth - 20,
                                35
                            );
                        }

                        if (rating != null)
                        {
                            rating.Location = new Point(
                                10,
                                imageHeight + 48
                            );

                            rating.Size = new Size(
                                cardWidth - 20,
                                25
                            );
                        }

                        if (price != null)
                        {
                            price.Location = new Point(
                                10,
                                imageHeight + 80
                            );

                            price.Size = new Size(
                                cardWidth - 20,
                                25
                            );
                        }

                        ApplyRoundedRegion(card, 14);
                    }
                    finally
                    {
                        card.ResumeLayout(true);
                    }
                }
            }
            finally
            {
                flpStoreGames.ResumeLayout(true);
            }
        }



        private void EnableDoubleBuffer(Control control)
        {
            typeof(Control)
                .GetProperty(
                    "DoubleBuffered",
                    BindingFlags.Instance |
                    BindingFlags.NonPublic)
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

        private void pnlStoreHeader_Paint(object sender, PaintEventArgs e)
        {
        }

        private void StorePage_Load(object sender, EventArgs e)
        {
        }

        private void cmbStoreSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }
    }
}
