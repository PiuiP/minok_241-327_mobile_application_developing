namespace FlashCards.App
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.miFile = new System.Windows.Forms.ToolStripMenuItem();
            this.miOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.miSave = new System.Windows.Forms.ToolStripMenuItem();
            this.miSaveAs = new System.Windows.Forms.ToolStripMenuItem();
            this.sep1 = new System.Windows.Forms.ToolStripSeparator();
            this.miExit = new System.Windows.Forms.ToolStripMenuItem();
            this.miDeck = new System.Windows.Forms.ToolStripMenuItem();
            this.miNewDeck = new System.Windows.Forms.ToolStripMenuItem();
            this.miDeleteDeck = new System.Windows.Forms.ToolStripMenuItem();
            this.sep2 = new System.Windows.Forms.ToolStripSeparator();
            this.miView = new System.Windows.Forms.ToolStripMenuItem();
            this.miTrain = new System.Windows.Forms.ToolStripMenuItem();
            this.miCard = new System.Windows.Forms.ToolStripMenuItem();
            this.miAddCard = new System.Windows.Forms.ToolStripMenuItem();
            this.miEditCard = new System.Windows.Forms.ToolStripMenuItem();
            this.miDeleteCard = new System.Windows.Forms.ToolStripMenuItem();
            this.miSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.miDark = new System.Windows.Forms.ToolStripMenuItem();
            this.miHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.miHelpTopic = new System.Windows.Forms.ToolStripMenuItem();
            this.miAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblDecks = new System.Windows.Forms.Label();
            this.lblCards = new System.Windows.Forms.Label();
            this.lbDecks = new System.Windows.Forms.ListBox();
            this.lvCards = new System.Windows.Forms.ListView();
            this.colQuestion = new System.Windows.Forms.ColumnHeader();
            this.colAnswer = new System.Windows.Forms.ColumnHeader();
            this.colImage = new System.Windows.Forms.ColumnHeader();
            this.tbDeckName = new System.Windows.Forms.TextBox();
            this.btnAddDeck = new System.Windows.Forms.Button();
            this.btnDeleteDeck = new System.Windows.Forms.Button();
            this.btnAddCard = new System.Windows.Forms.Button();
            this.btnEditCard = new System.Windows.Forms.Button();
            this.btnDeleteCard = new System.Windows.Forms.Button();
            this.btnView = new System.Windows.Forms.Button();
            this.btnTrain = new System.Windows.Forms.Button();
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miFile,
            this.miDeck,
            this.miCard,
            this.miSettings,
            this.miHelp});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(960, 24);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip";
            // 
            // miFile
            // 
            this.miFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miOpen,
            this.miSave,
            this.miSaveAs,
            this.sep1,
            this.miExit});
            this.miFile.Name = "miFile";
            this.miFile.Size = new System.Drawing.Size(260, 26);
            this.miFile.Text = "&Файл";
            // 
            // miOpen
            // 
            this.miOpen.Name = "miOpen";
            this.miOpen.Size = new System.Drawing.Size(260, 26);
            this.miOpen.ShortcutKeys = ((System.Windows.Forms.Keys)(Keys.Control | Keys.O));
            this.miOpen.Text = "Открыть файл…";
            this.miOpen.Click += new System.EventHandler(this.miOpen_Click);
            // 
            // miSave
            // 
            this.miSave.Name = "miSave";
            this.miSave.Size = new System.Drawing.Size(260, 26);
            this.miSave.ShortcutKeys = ((System.Windows.Forms.Keys)(Keys.Control | Keys.S));
            this.miSave.Text = "Сохранить";
            this.miSave.Click += new System.EventHandler(this.miSave_Click);
            // 
            // miSaveAs
            // 
            this.miSaveAs.Name = "miSaveAs";
            this.miSaveAs.Size = new System.Drawing.Size(260, 26);
            this.miSaveAs.Text = "Сохранить как…";
            this.miSaveAs.Click += new System.EventHandler(this.miSaveAs_Click);
            // 
            // sep1
            // 
            this.sep1.Name = "sep1";
            this.sep1.Size = new System.Drawing.Size(260, 6);
            // 
            // miExit
            // 
            this.miExit.Name = "miExit";
            this.miExit.Size = new System.Drawing.Size(260, 26);
            this.miExit.Text = "Выход";
            this.miExit.Click += new System.EventHandler(this.miExit_Click);
            // 
            // miDeck
            // 
            this.miDeck.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miNewDeck,
            this.miDeleteDeck,
            this.sep2,
            this.miView,
            this.miTrain});
            this.miDeck.Name = "miDeck";
            this.miDeck.Size = new System.Drawing.Size(260, 26);
            this.miDeck.Text = "&Колода";
            // 
            // miNewDeck
            // 
            this.miNewDeck.Name = "miNewDeck";
            this.miNewDeck.Size = new System.Drawing.Size(260, 26);
            this.miNewDeck.ShortcutKeys = ((System.Windows.Forms.Keys)(Keys.Control | Keys.N));
            this.miNewDeck.Text = "Новая колода";
            this.miNewDeck.Click += new System.EventHandler(this.miNewDeck_Click);
            // 
            // miDeleteDeck
            // 
            this.miDeleteDeck.Name = "miDeleteDeck";
            this.miDeleteDeck.Size = new System.Drawing.Size(260, 26);
            this.miDeleteDeck.Text = "Удалить колоду";
            this.miDeleteDeck.Click += new System.EventHandler(this.miDeleteDeck_Click);
            // 
            // sep2
            // 
            this.sep2.Name = "sep2";
            this.sep2.Size = new System.Drawing.Size(260, 6);
            // 
            // miView
            // 
            this.miView.Name = "miView";
            this.miView.Size = new System.Drawing.Size(260, 26);
            this.miView.ShortcutKeys = ((System.Windows.Forms.Keys)(Keys.F5));
            this.miView.Text = "Просмотр";
            this.miView.Click += new System.EventHandler(this.miView_Click);
            // 
            // miTrain
            // 
            this.miTrain.Name = "miTrain";
            this.miTrain.Size = new System.Drawing.Size(260, 26);
            this.miTrain.ShortcutKeys = ((System.Windows.Forms.Keys)(Keys.F6));
            this.miTrain.Text = "Тренировка";
            this.miTrain.Click += new System.EventHandler(this.miTrain_Click);
            // 
            // miCard
            // 
            this.miCard.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miAddCard,
            this.miEditCard,
            this.miDeleteCard});
            this.miCard.Name = "miCard";
            this.miCard.Size = new System.Drawing.Size(260, 26);
            this.miCard.Text = "&Карточка";
            // 
            // miAddCard
            // 
            this.miAddCard.Name = "miAddCard";
            this.miAddCard.Size = new System.Drawing.Size(260, 26);
            this.miAddCard.ShortcutKeys = ((System.Windows.Forms.Keys)(Keys.Control | Keys.Shift | Keys.N));
            this.miAddCard.Text = "Добавить…";
            this.miAddCard.Click += new System.EventHandler(this.miAddCard_Click);
            // 
            // miEditCard
            // 
            this.miEditCard.Name = "miEditCard";
            this.miEditCard.Size = new System.Drawing.Size(260, 26);
            this.miEditCard.ShortcutKeys = ((System.Windows.Forms.Keys)(Keys.F2));
            this.miEditCard.Text = "Изменить…";
            this.miEditCard.Click += new System.EventHandler(this.miEditCard_Click);
            // 
            // miDeleteCard
            // 
            this.miDeleteCard.Name = "miDeleteCard";
            this.miDeleteCard.Size = new System.Drawing.Size(260, 26);
            this.miDeleteCard.Text = "Удалить";
            this.miDeleteCard.Click += new System.EventHandler(this.miDeleteCard_Click);
            // 
            // miSettings
            // 
            this.miSettings.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miDark});
            this.miSettings.Name = "miSettings";
            this.miSettings.Size = new System.Drawing.Size(260, 26);
            this.miSettings.Text = "&Настройки";
            // 
            // miDark
            // 
            this.miDark.Name = "miDark";
            this.miDark.Size = new System.Drawing.Size(260, 26);
            this.miDark.ShortcutKeys = ((System.Windows.Forms.Keys)(Keys.Control | Keys.T));
            this.miDark.Text = "Тёмная тема";
            this.miDark.CheckOnClick = true;
            this.miDark.CheckedChanged += new System.EventHandler(this.miDark_CheckedChanged);
            // 
            // miHelp
            // 
            this.miHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miHelpTopic,
            this.miAbout});
            this.miHelp.Name = "miHelp";
            this.miHelp.Size = new System.Drawing.Size(260, 26);
            this.miHelp.Text = "&Справка";
            // 
            // miHelpTopic
            // 
            this.miHelpTopic.Name = "miHelpTopic";
            this.miHelpTopic.Size = new System.Drawing.Size(260, 26);
            this.miHelpTopic.ShortcutKeys = ((System.Windows.Forms.Keys)(Keys.F1));
            this.miHelpTopic.Text = "Справка по управлению";
            this.miHelpTopic.Click += new System.EventHandler(this.miHelpTopic_Click);
            // 
            // miAbout
            // 
            this.miAbout.Name = "miAbout";
            this.miAbout.Size = new System.Drawing.Size(260, 26);
            this.miAbout.Text = "О программе";
            this.miAbout.Click += new System.EventHandler(this.miAbout_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus});
            this.statusStrip.Location = new System.Drawing.Point(0, 498);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(960, 22);
            this.statusStrip.TabIndex = 1;
            this.statusStrip.Text = "statusStrip";
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(50, 17);
            this.lblStatus.Text = "Готово";
            // 
            // lblDecks
            // 
            this.lblDecks.Location = new System.Drawing.Point(12, 34);
            this.lblDecks.Name = "lblDecks";
            this.lblDecks.Size = new System.Drawing.Size(80, 15);
            this.lblDecks.Text = "Колоды";
            this.lblDecks.AutoSize = true;
            this.lblDecks.TabIndex = 2;
            // 
            // lblCards
            // 
            this.lblCards.Location = new System.Drawing.Point(280, 34);
            this.lblCards.Name = "lblCards";
            this.lblCards.Size = new System.Drawing.Size(668, 15);
            this.lblCards.Text = "Карточки";
            this.lblCards.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblCards.AutoEllipsis = true;
            this.lblCards.TabIndex = 2;
            // 
            // lbDecks
            // 
            this.lbDecks.Location = new System.Drawing.Point(12, 54);
            this.lbDecks.Name = "lbDecks";
            this.lbDecks.Size = new System.Drawing.Size(250, 366);
            this.lbDecks.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lbDecks.FormattingEnabled = true;
            this.lbDecks.ItemHeight = 15;
            this.lbDecks.TabIndex = 3;
            this.lbDecks.SelectedIndexChanged += new System.EventHandler(this.lbDecks_SelectedIndexChanged);
            // 
            // lvCards
            // 
            this.lvCards.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colQuestion,
            this.colAnswer,
            this.colImage});
            this.lvCards.Location = new System.Drawing.Point(280, 54);
            this.lvCards.Name = "lvCards";
            this.lvCards.Size = new System.Drawing.Size(668, 366);
            this.lvCards.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lvCards.FullRowSelect = true;
            this.lvCards.GridLines = true;
            this.lvCards.HideSelection = false;
            this.lvCards.MultiSelect = false;
            this.lvCards.UseCompatibleStateImageBehavior = false;
            this.lvCards.View = System.Windows.Forms.View.Details;
            this.lvCards.TabIndex = 4;
            this.lvCards.DoubleClick += new System.EventHandler(this.lvCards_DoubleClick);
            this.lvCards.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lvCards_KeyDown);
            // 
            // colQuestion
            // 
            this.colQuestion.Text = "Вопрос";
            this.colQuestion.Width = 270;
            // 
            // colAnswer
            // 
            this.colAnswer.Text = "Ответ";
            this.colAnswer.Width = 270;
            // 
            // colImage
            // 
            this.colImage.Text = "Картинка";
            this.colImage.Width = 80;
            // 
            // tbDeckName
            // 
            this.tbDeckName.Location = new System.Drawing.Point(12, 428);
            this.tbDeckName.Name = "tbDeckName";
            this.tbDeckName.Size = new System.Drawing.Size(250, 23);
            this.tbDeckName.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.tbDeckName.PlaceholderText = "название новой колоды";
            this.tbDeckName.TabIndex = 5;
            this.tbDeckName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbDeckName_KeyDown);
            // 
            // btnAddDeck
            // 
            this.btnAddDeck.Location = new System.Drawing.Point(12, 458);
            this.btnAddDeck.Name = "btnAddDeck";
            this.btnAddDeck.Size = new System.Drawing.Size(120, 30);
            this.btnAddDeck.Text = "Создать колоду";
            this.btnAddDeck.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnAddDeck.UseVisualStyleBackColor = true;
            this.btnAddDeck.TabIndex = 6;
            this.btnAddDeck.Click += new System.EventHandler(this.btnAddDeck_Click);
            // 
            // btnDeleteDeck
            // 
            this.btnDeleteDeck.Location = new System.Drawing.Point(142, 458);
            this.btnDeleteDeck.Name = "btnDeleteDeck";
            this.btnDeleteDeck.Size = new System.Drawing.Size(120, 30);
            this.btnDeleteDeck.Text = "Удалить колоду";
            this.btnDeleteDeck.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnDeleteDeck.UseVisualStyleBackColor = true;
            this.btnDeleteDeck.TabIndex = 7;
            this.btnDeleteDeck.Click += new System.EventHandler(this.btnDeleteDeck_Click);
            // 
            // btnAddCard
            // 
            this.btnAddCard.Location = new System.Drawing.Point(280, 428);
            this.btnAddCard.Name = "btnAddCard";
            this.btnAddCard.Size = new System.Drawing.Size(120, 30);
            this.btnAddCard.Text = "Добавить";
            this.btnAddCard.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnAddCard.UseVisualStyleBackColor = true;
            this.btnAddCard.TabIndex = 8;
            this.btnAddCard.Click += new System.EventHandler(this.btnAddCard_Click);
            // 
            // btnEditCard
            // 
            this.btnEditCard.Location = new System.Drawing.Point(410, 428);
            this.btnEditCard.Name = "btnEditCard";
            this.btnEditCard.Size = new System.Drawing.Size(120, 30);
            this.btnEditCard.Text = "Изменить";
            this.btnEditCard.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnEditCard.UseVisualStyleBackColor = true;
            this.btnEditCard.TabIndex = 9;
            this.btnEditCard.Click += new System.EventHandler(this.btnEditCard_Click);
            // 
            // btnDeleteCard
            // 
            this.btnDeleteCard.Location = new System.Drawing.Point(540, 428);
            this.btnDeleteCard.Name = "btnDeleteCard";
            this.btnDeleteCard.Size = new System.Drawing.Size(120, 30);
            this.btnDeleteCard.Text = "Удалить";
            this.btnDeleteCard.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnDeleteCard.UseVisualStyleBackColor = true;
            this.btnDeleteCard.TabIndex = 10;
            this.btnDeleteCard.Click += new System.EventHandler(this.btnDeleteCard_Click);
            // 
            // btnView
            // 
            this.btnView.Location = new System.Drawing.Point(700, 458);
            this.btnView.Name = "btnView";
            this.btnView.Size = new System.Drawing.Size(120, 30);
            this.btnView.Text = "Просмотр";
            this.btnView.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnView.UseVisualStyleBackColor = true;
            this.btnView.TabIndex = 11;
            this.btnView.Click += new System.EventHandler(this.btnView_Click);
            // 
            // btnTrain
            // 
            this.btnTrain.Location = new System.Drawing.Point(828, 458);
            this.btnTrain.Name = "btnTrain";
            this.btnTrain.Size = new System.Drawing.Size(120, 30);
            this.btnTrain.Text = "Тренировка";
            this.btnTrain.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnTrain.UseVisualStyleBackColor = true;
            this.btnTrain.TabIndex = 12;
            this.btnTrain.Click += new System.EventHandler(this.btnTrain_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 520);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(800, 480);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FlashCards — карточки для запоминания";
            this.Controls.Add(this.btnTrain);
            this.Controls.Add(this.btnView);
            this.Controls.Add(this.btnDeleteCard);
            this.Controls.Add(this.btnEditCard);
            this.Controls.Add(this.btnAddCard);
            this.Controls.Add(this.btnDeleteDeck);
            this.Controls.Add(this.btnAddDeck);
            this.Controls.Add(this.tbDeckName);
            this.Controls.Add(this.lvCards);
            this.Controls.Add(this.lbDecks);
            this.Controls.Add(this.lblCards);
            this.Controls.Add(this.lblDecks);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.statusStrip.ResumeLayout(false);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem miFile;
        private System.Windows.Forms.ToolStripMenuItem miOpen;
        private System.Windows.Forms.ToolStripMenuItem miSave;
        private System.Windows.Forms.ToolStripMenuItem miSaveAs;
        private System.Windows.Forms.ToolStripSeparator sep1;
        private System.Windows.Forms.ToolStripMenuItem miExit;
        private System.Windows.Forms.ToolStripMenuItem miDeck;
        private System.Windows.Forms.ToolStripMenuItem miNewDeck;
        private System.Windows.Forms.ToolStripMenuItem miDeleteDeck;
        private System.Windows.Forms.ToolStripSeparator sep2;
        private System.Windows.Forms.ToolStripMenuItem miView;
        private System.Windows.Forms.ToolStripMenuItem miTrain;
        private System.Windows.Forms.ToolStripMenuItem miCard;
        private System.Windows.Forms.ToolStripMenuItem miAddCard;
        private System.Windows.Forms.ToolStripMenuItem miEditCard;
        private System.Windows.Forms.ToolStripMenuItem miDeleteCard;
        private System.Windows.Forms.ToolStripMenuItem miSettings;
        private System.Windows.Forms.ToolStripMenuItem miDark;
        private System.Windows.Forms.ToolStripMenuItem miHelp;
        private System.Windows.Forms.ToolStripMenuItem miHelpTopic;
        private System.Windows.Forms.ToolStripMenuItem miAbout;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.Label lblDecks;
        private System.Windows.Forms.Label lblCards;
        private System.Windows.Forms.ListBox lbDecks;
        private System.Windows.Forms.ListView lvCards;
        private System.Windows.Forms.ColumnHeader colQuestion;
        private System.Windows.Forms.ColumnHeader colAnswer;
        private System.Windows.Forms.ColumnHeader colImage;
        private System.Windows.Forms.TextBox tbDeckName;
        private System.Windows.Forms.Button btnAddDeck;
        private System.Windows.Forms.Button btnDeleteDeck;
        private System.Windows.Forms.Button btnAddCard;
        private System.Windows.Forms.Button btnEditCard;
        private System.Windows.Forms.Button btnDeleteCard;
        private System.Windows.Forms.Button btnView;
        private System.Windows.Forms.Button btnTrain;
    }
}
