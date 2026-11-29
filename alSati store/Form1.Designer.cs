namespace alSati_store
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            btnAddGame = new Button();
            btnStore = new Button();
            btnLibrary = new Button();
            btnWishlist = new Button();
            btnHome = new Button();

            pnlBrand = new Panel();
            lblBrandIcon = new Label();
            lblBrandSubtitle = new Label();
            lblLogo = new Label();

            pnlMain = new Panel();

            pnlTopBar = new Panel();
            pnlUser = new Panel();
            lblUserIcon = new Label();
            lblUserName = new Label();
            pnlSearch = new Panel();
            lblSearchIcon = new Label();
            txtSearch = new TextBox();

            pnlFeatured = new Panel();
            picFeaturedGame = new PictureBox();
            pnlGameInfo = new Panel();
            lblGameTitle = new Label();
            lblGameRating = new Label();
            lblGamePrice = new Label();

            pnlTagRPG = new Panel();
            lblTagRPG = new Label();
            pnlTagAction = new Panel();
            lblTagAction = new Label();
            pnlTagAdventure = new Panel();
            lblTagAdventure = new Label();

            pnlSlideIndicators = new Panel();
            lblIndicator1 = new Label();
            lblIndicator2 = new Label();
            lblIndicator3 = new Label();
            lblIndicator4 = new Label();

            pnlDiscover = new Panel();
            lblDiscoverTitle = new Label();
            flpGames = new HiddenScrollFlowLayoutPanel();
            btnDiscoverLeft = new Button();
            btnDiscoverRight = new Button();

            pnlRecommended = new Panel();
            lblRecommendedTitle = new Label();
            flpRecommended = new HiddenScrollFlowLayoutPanel();
            btnRecommendedLeft = new Button();
            btnRecommendedRight = new Button();

            oracleCommandBuilder1 = new Oracle.ManagedDataAccess.Client.OracleCommandBuilder();

            pnlSidebar.SuspendLayout();
            pnlBrand.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlTopBar.SuspendLayout();
            pnlUser.SuspendLayout();
            pnlSearch.SuspendLayout();
            pnlFeatured.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picFeaturedGame).BeginInit();
            pnlGameInfo.SuspendLayout();
            pnlTagRPG.SuspendLayout();
            pnlTagAction.SuspendLayout();
            pnlTagAdventure.SuspendLayout();
            pnlSlideIndicators.SuspendLayout();
            pnlDiscover.SuspendLayout();
            flpGames.SuspendLayout();
            pnlRecommended.SuspendLayout();
            flpRecommended.SuspendLayout();

            SuspendLayout();

            // pnlSidebar
            pnlSidebar.BackColor = Color.FromArgb(20, 14, 27);
            pnlSidebar.Controls.Add(btnAddGame);
            pnlSidebar.Controls.Add(btnStore);
            pnlSidebar.Controls.Add(btnLibrary);
            pnlSidebar.Controls.Add(btnWishlist);
            pnlSidebar.Controls.Add(btnHome);
            pnlSidebar.Controls.Add(pnlBrand);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(225, 900);
            pnlSidebar.TabIndex = 0;

            // pnlBrand
            pnlBrand.BackColor = Color.FromArgb(20, 14, 27);
            pnlBrand.Dock = DockStyle.Top;
            pnlBrand.Height = 155;
            pnlBrand.Name = "pnlBrand";
            pnlBrand.TabIndex = 0;

            // lblBrandIcon
            lblBrandIcon.BackColor = Color.FromArgb(52, 28, 52);
            lblBrandIcon.Font = new Font("Segoe UI Symbol", 28F, FontStyle.Bold);
            lblBrandIcon.ForeColor = Color.FromArgb(235, 95, 155);
            lblBrandIcon.Location = new Point(80, 16);
            lblBrandIcon.Name = "lblBrandIcon";
            lblBrandIcon.Size = new Size(64, 64);
            lblBrandIcon.TabIndex = 0;
            lblBrandIcon.Text = "✦";
            lblBrandIcon.TextAlign = ContentAlignment.MiddleCenter;

            // lblLogo
            lblLogo.BackColor = Color.Transparent;
            lblLogo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(10, 86);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(205, 32);
            lblLogo.TabIndex = 1;
            lblLogo.Text = "alSati Store";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            // lblBrandSubtitle
            lblBrandSubtitle.BackColor = Color.Transparent;
            lblBrandSubtitle.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold);
            lblBrandSubtitle.ForeColor = Color.FromArgb(165, 145, 175);
            lblBrandSubtitle.Location = new Point(10, 118);
            lblBrandSubtitle.Name = "lblBrandSubtitle";
            lblBrandSubtitle.Size = new Size(205, 22);
            lblBrandSubtitle.TabIndex = 2;
            lblBrandSubtitle.Text = "YOUR GAMING WORLD";
            lblBrandSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            pnlBrand.Controls.Add(lblBrandIcon);
            pnlBrand.Controls.Add(lblLogo);
            pnlBrand.Controls.Add(lblBrandSubtitle);

            // btnHome
            ConfigureNavigationButton(btnHome, "⌂   Home", 1);
            btnHome.BackColor = Color.FromArgb(215, 72, 134);
            btnHome.ForeColor = Color.White;
            btnHome.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnHome.Click += btnHome_Click;

            // btnWishlist
            ConfigureNavigationButton(btnWishlist, "♡   Wishlist", 2);
            btnWishlist.Click += btnWishlist_Click;

            // btnLibrary
            ConfigureNavigationButton(btnLibrary, "▣   Library", 3);
            btnLibrary.Click += btnLibrary_Click;

            // btnStore
            ConfigureNavigationButton(btnStore, "▦   Store", 4);
            btnStore.Click += btnStore_Click;

            // btnAddGame
            ConfigureNavigationButton(btnAddGame, "＋   Add Game", 5);
            btnAddGame.Visible = false;
            btnAddGame.Click += btnAddGame_Click;

            // pnlMain
            pnlMain.BackColor = Color.FromArgb(14, 10, 20);
            pnlMain.Controls.Add(pnlRecommended);
            pnlMain.Controls.Add(pnlDiscover);
            pnlMain.Controls.Add(pnlFeatured);
            pnlMain.Controls.Add(pnlTopBar);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(26, 16, 26, 20);
            pnlMain.TabIndex = 1;
            pnlMain.AutoScroll = true;

            // pnlTopBar
            pnlTopBar.BackColor = Color.Transparent;
            pnlTopBar.Controls.Add(pnlUser);
            pnlTopBar.Controls.Add(pnlSearch);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Height = 68;
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.TabIndex = 0;

            // pnlSearch
            pnlSearch.BackColor = Color.FromArgb(30, 22, 40);
            pnlSearch.Controls.Add(lblSearchIcon);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Location = new Point(4, 10);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(430, 44);
            pnlSearch.TabIndex = 1;

            // lblSearchIcon
            lblSearchIcon.BackColor = Color.Transparent;
            lblSearchIcon.Font = new Font("Segoe UI Symbol", 18F);
            lblSearchIcon.ForeColor = Color.FromArgb(185, 165, 205);
            lblSearchIcon.Location = new Point(6, 0);
            lblSearchIcon.Name = "lblSearchIcon";
            lblSearchIcon.Size = new Size(38, 42);
            lblSearchIcon.TabIndex = 1;
            lblSearchIcon.Text = "⌕";
            lblSearchIcon.TextAlign = ContentAlignment.MiddleCenter;

            // txtSearch
            txtSearch.BackColor = Color.FromArgb(30, 22, 40);
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.ForeColor = Color.White;
            txtSearch.Location = new Point(48, 11);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search games, genres...";
            txtSearch.Size = new Size(365, 25);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += textBox1_TextChanged;

            // pnlUser
            pnlUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlUser.BackColor = Color.FromArgb(30, 22, 40);
            pnlUser.Controls.Add(lblUserIcon);
            pnlUser.Controls.Add(lblUserName);
            pnlUser.Location = new Point(650, 10);
            pnlUser.Name = "pnlUser";
            pnlUser.Size = new Size(190, 44);
            pnlUser.TabIndex = 2;

            // lblUserIcon
            lblUserIcon.BackColor = Color.Transparent;
            lblUserIcon.Font = new Font("Segoe UI Symbol", 16F);
            lblUserIcon.ForeColor = Color.FromArgb(215, 72, 134);
            lblUserIcon.Location = new Point(6, 0);
            lblUserIcon.Name = "lblUserIcon";
            lblUserIcon.Size = new Size(38, 44);
            lblUserIcon.TabIndex = 1;
            lblUserIcon.Text = "◉";
            lblUserIcon.TextAlign = ContentAlignment.MiddleCenter;

            // lblUserName
            lblUserName.BackColor = Color.Transparent;
            lblUserName.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblUserName.ForeColor = Color.White;
            lblUserName.Location = new Point(48, 0);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(130, 44);
            lblUserName.TabIndex = 0;
            lblUserName.Text = "Guest";
            lblUserName.TextAlign = ContentAlignment.MiddleLeft;

            // pnlFeatured
            pnlFeatured.BackColor = Color.FromArgb(24, 17, 33);
            pnlFeatured.Controls.Add(pnlSlideIndicators);
            pnlFeatured.Controls.Add(pnlGameInfo);
            pnlFeatured.Controls.Add(picFeaturedGame);
            pnlFeatured.Dock = DockStyle.Top;
            pnlFeatured.Height = 440;
            pnlFeatured.Name = "pnlFeatured";
            pnlFeatured.TabIndex = 1;
            pnlFeatured.Margin = new Padding(0, 0, 0, 20);

            // picFeaturedGame
            picFeaturedGame.BackColor = Color.FromArgb(24, 17, 33);
            picFeaturedGame.Dock = DockStyle.Fill;
            picFeaturedGame.Name = "picFeaturedGame";
            picFeaturedGame.SizeMode = PictureBoxSizeMode.StretchImage;
            picFeaturedGame.TabIndex = 0;
            picFeaturedGame.TabStop = false;

            // pnlGameInfo
            pnlGameInfo.BackColor = Color.Transparent;
            pnlGameInfo.Controls.Add(lblGameTitle);
            pnlGameInfo.Controls.Add(lblGameRating);
            pnlGameInfo.Controls.Add(lblGamePrice);
            pnlGameInfo.Controls.Add(pnlTagRPG);
            pnlGameInfo.Controls.Add(pnlTagAction);
            pnlGameInfo.Controls.Add(pnlTagAdventure);
            pnlGameInfo.Dock = DockStyle.Bottom;
            pnlGameInfo.Height = 145;
            pnlGameInfo.Name = "pnlGameInfo";
            pnlGameInfo.TabIndex = 2;

            // lblGameTitle
            lblGameTitle.BackColor = Color.Transparent;
            lblGameTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblGameTitle.ForeColor = Color.White;
            lblGameTitle.Location = new Point(34, 210);
            lblGameTitle.Name = "lblGameTitle";
            lblGameTitle.Size = new Size(650, 52);
            lblGameTitle.TabIndex = 0;
            lblGameTitle.Text = "Featured Game";
            lblGameTitle.TextAlign = ContentAlignment.MiddleLeft;

            // lblGameRating
            lblGameRating.BackColor = Color.Transparent;
            lblGameRating.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGameRating.ForeColor = Color.FromArgb(255, 196, 82);
            lblGameRating.Location = new Point(36, 266);
            lblGameRating.Name = "lblGameRating";
            lblGameRating.Size = new Size(280, 26);
            lblGameRating.TabIndex = 1;
            lblGameRating.Text = "★  0.0 / 5";

            // lblGamePrice
            lblGamePrice.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblGamePrice.BackColor = Color.FromArgb(40, 29, 54);
            lblGamePrice.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblGamePrice.ForeColor = Color.White;
            lblGamePrice.Location = new Point(650, 340);
            lblGamePrice.Name = "lblGamePrice";
            lblGamePrice.Size = new Size(140, 42);
            lblGamePrice.TabIndex = 4;
            lblGamePrice.Text = "$29.99";
            lblGamePrice.TextAlign = ContentAlignment.MiddleCenter;

            // Tags
            ConfigureTagPanel(pnlTagRPG, lblTagRPG, "RPG",
                Color.FromArgb(56, 38, 72), 36, 300, 65);

            ConfigureTagPanel(pnlTagAction, lblTagAction, "Action",
                Color.FromArgb(56, 38, 72), 110, 300, 70);

            ConfigureTagPanel(pnlTagAdventure, lblTagAdventure, "Adventure",
                Color.FromArgb(56, 38, 72), 190, 300, 100);

            // pnlSlideIndicators
            pnlSlideIndicators.Anchor = AnchorStyles.Bottom;
            pnlSlideIndicators.BackColor = Color.Transparent;
            pnlSlideIndicators.Controls.Add(lblIndicator1);
            pnlSlideIndicators.Controls.Add(lblIndicator2);
            pnlSlideIndicators.Controls.Add(lblIndicator3);
            pnlSlideIndicators.Controls.Add(lblIndicator4);
            pnlSlideIndicators.Location = new Point(350, 405);
            pnlSlideIndicators.Name = "pnlSlideIndicators";
            pnlSlideIndicators.Size = new Size(166, 20);
            pnlSlideIndicators.TabIndex = 5;

            ConfigureIndicator(lblIndicator1, 0, true);
            ConfigureIndicator(lblIndicator2, 42, false);
            ConfigureIndicator(lblIndicator3, 84, false);
            ConfigureIndicator(lblIndicator4, 126, false);

            // pnlDiscover
            pnlDiscover.BackColor = Color.Transparent;
            pnlDiscover.Controls.Add(lblDiscoverTitle);
            pnlDiscover.Controls.Add(flpGames);
            pnlDiscover.Controls.Add(btnDiscoverLeft);
            pnlDiscover.Controls.Add(btnDiscoverRight);
            pnlDiscover.Dock = DockStyle.Top;
            pnlDiscover.Height = 456;
            pnlDiscover.Name = "pnlDiscover";
            pnlDiscover.TabIndex = 2;

            // lblDiscoverTitle
            lblDiscoverTitle.BackColor = Color.Transparent;
            lblDiscoverTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblDiscoverTitle.ForeColor = Color.White;
            lblDiscoverTitle.Location = new Point(2, 10);
            lblDiscoverTitle.Name = "lblDiscoverTitle";
            lblDiscoverTitle.Size = new Size(350, 40);
            lblDiscoverTitle.TabIndex = 0;
            lblDiscoverTitle.Text = "Discover Games";
            lblDiscoverTitle.TextAlign = ContentAlignment.MiddleLeft;

            // flpGames
            flpGames.AutoScroll = true;
            flpGames.BackColor = Color.Transparent;
            flpGames.Dock = DockStyle.Bottom;
            flpGames.FlowDirection = FlowDirection.LeftToRight;
            flpGames.Location = new Point(0, 54);
            flpGames.Name = "flpGames";
            flpGames.Padding = new Padding(0);
            flpGames.Size = new Size(850, 400);
            flpGames.TabIndex = 1;
            flpGames.WrapContents = false;

            ConfigureArrowButton(btnDiscoverLeft, "btnDiscoverLeft", "‹", 0);
            ConfigureArrowButton(btnDiscoverRight, "btnDiscoverRight", "›", 0);

            // pnlRecommended
            pnlRecommended.BackColor = Color.Transparent;
            pnlRecommended.Controls.Add(lblRecommendedTitle);
            pnlRecommended.Controls.Add(flpRecommended);
            pnlRecommended.Controls.Add(btnRecommendedLeft);
            pnlRecommended.Controls.Add(btnRecommendedRight);
            pnlRecommended.Dock = DockStyle.Top;
            pnlRecommended.Height = 456;
            pnlRecommended.Name = "pnlRecommended";
            pnlRecommended.TabIndex = 3;

            // lblRecommendedTitle
            lblRecommendedTitle.BackColor = Color.Transparent;
            lblRecommendedTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblRecommendedTitle.ForeColor = Color.White;
            lblRecommendedTitle.Location = new Point(2, 10);
            lblRecommendedTitle.Name = "lblRecommendedTitle";
            lblRecommendedTitle.Size = new Size(400, 40);
            lblRecommendedTitle.TabIndex = 0;
            lblRecommendedTitle.Text = "Recommended for You";
            lblRecommendedTitle.TextAlign = ContentAlignment.MiddleLeft;

            // flpRecommended
            flpRecommended.AutoScroll = true;
            flpRecommended.BackColor = Color.Transparent;
            flpRecommended.Dock = DockStyle.Bottom;
            flpRecommended.FlowDirection = FlowDirection.LeftToRight;
            flpRecommended.Location = new Point(0, 54);
            flpRecommended.Name = "flpRecommended";
            flpRecommended.Padding = new Padding(0);
            flpRecommended.Size = new Size(850, 400);
            flpRecommended.TabIndex = 1;
            flpRecommended.WrapContents = false;

            ConfigureArrowButton(btnRecommendedLeft, "btnRecommendedLeft", "‹", 0);
            ConfigureArrowButton(btnRecommendedRight, "btnRecommendedRight", "›", 0);

            // MainForm
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(14, 10, 20);
            ClientSize = new Size(1440, 900);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1100, 700);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "alSati Store";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;

            pnlSidebar.ResumeLayout(false);
            pnlBrand.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            pnlTopBar.ResumeLayout(false);
            pnlUser.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();

            pnlFeatured.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picFeaturedGame).EndInit();
            pnlGameInfo.ResumeLayout(false);
            pnlTagRPG.ResumeLayout(false);
            pnlTagAction.ResumeLayout(false);
            pnlTagAdventure.ResumeLayout(false);
            pnlSlideIndicators.ResumeLayout(false);

            pnlDiscover.ResumeLayout(false);
            flpGames.ResumeLayout(false);

            pnlRecommended.ResumeLayout(false);
            flpRecommended.ResumeLayout(false);

            ResumeLayout(false);
        }

        private void ConfigureNavigationButton(Button button, string text, int tabIndex)
        {
            button.BackColor = Color.FromArgb(20, 14, 27);
            button.Cursor = Cursors.Hand;
            button.Dock = DockStyle.Top;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 30, 56);
            button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI", 10.5F);
            button.ForeColor = Color.FromArgb(195, 188, 212);
            button.Height = 52;
            button.Name = "btn" + text.Replace(" ", "")
                .Replace("⌂", "")
                .Replace("♡", "")
                .Replace("▣", "")
                .Replace("▦", "")
                .Replace("＋", "");
            button.TabIndex = tabIndex;
            button.Text = text;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(22, 0, 0, 0);
            button.UseVisualStyleBackColor = false;
        }

        private void ConfigureTagPanel(
            Panel panel,
            Label label,
            string text,
            Color color,
            int x,
            int y,
            int width)
        {
            panel.BackColor = color;
            panel.Controls.Add(label);
            panel.Location = new Point(x, y);
            panel.Name = "pnlTag" + text;
            panel.Size = new Size(width, 26);
            panel.TabIndex = 1;

            label.BackColor = Color.Transparent;
            label.Dock = DockStyle.Fill;
            label.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(235, 225, 245);
            label.Name = "lblTag" + text;
            label.Text = text;
            label.TextAlign = ContentAlignment.MiddleCenter;
        }

        private void ConfigureIndicator(Label indicator, int x, bool active)
        {
            indicator.BackColor = active
                ? Color.FromArgb(215, 72, 134)
                : Color.FromArgb(140, 135, 160);

            indicator.Location = new Point(x, 6);
            indicator.Name = "lblIndicator" + (x / 42 + 1);
            indicator.Size = active ? new Size(32, 7) : new Size(10, 7);
            indicator.TabIndex = 0;
            indicator.Text = "";
        }

        private void ConfigureArrowButton(
            Button button,
            string controlName,
            string symbol,
            int x)
        {
            button.BackColor = Color.FromArgb(44, 32, 58);
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(215, 72, 134);
            button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            button.ForeColor = Color.White;
            button.Location = new Point(x, 165);
            button.Name = controlName;
            button.Size = new Size(42, 54);
            button.TabIndex = 10;
            button.Text = symbol;
            button.UseVisualStyleBackColor = false;
            button.Visible = false;
            button.BringToFront();
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlBrand;
        private Label lblBrandIcon;
        private Label lblBrandSubtitle;
        private Label lblLogo;

        private Button btnStore;
        private Button btnLibrary;
        private Button btnWishlist;
        private Button btnHome;
        private Button btnAddGame;

        private Panel pnlMain;

        private Panel pnlDiscover;
        private Label lblDiscoverTitle;
        private HiddenScrollFlowLayoutPanel flpGames;
        private Button btnDiscoverLeft;
        private Button btnDiscoverRight;

        private Panel pnlRecommended;
        private Label lblRecommendedTitle;
        private HiddenScrollFlowLayoutPanel flpRecommended;
        private Button btnRecommendedLeft;
        private Button btnRecommendedRight;

        private Panel pnlFeatured;
        private Panel pnlGameInfo;
        private Panel pnlSlideIndicators;

        private Label lblIndicator4;
        private Label lblIndicator3;
        private Label lblIndicator2;
        private Label lblIndicator1;

        private Label lblGameTitle;
        private Label lblGameRating;
        private Label lblGamePrice;

        private Panel pnlTagAdventure;
        private Label lblTagAdventure;
        private Panel pnlTagAction;
        private Label lblTagAction;
        private Panel pnlTagRPG;
        private Label lblTagRPG;

        private PictureBox picFeaturedGame;

        private Panel pnlTopBar;
        private Panel pnlUser;
        private Label lblUserIcon;
        private Label lblUserName;
        private Panel pnlSearch;
        private Label lblSearchIcon;
        private TextBox txtSearch;

        private Oracle.ManagedDataAccess.Client.OracleCommandBuilder oracleCommandBuilder1;
    }
}