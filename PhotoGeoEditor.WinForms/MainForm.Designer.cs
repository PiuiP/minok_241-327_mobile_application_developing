namespace PhotoGeoEditor.WinForms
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.miFile = new System.Windows.Forms.ToolStripMenuItem();
            this.miOpenFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.miAddFiles = new System.Windows.Forms.ToolStripMenuItem();
            this.sep1 = new System.Windows.Forms.ToolStripSeparator();
            this.miSaveProject = new System.Windows.Forms.ToolStripMenuItem();
            this.miLoadProject = new System.Windows.Forms.ToolStripMenuItem();
            this.sep2 = new System.Windows.Forms.ToolStripSeparator();
            this.miWriteExif = new System.Windows.Forms.ToolStripMenuItem();
            this.sep3 = new System.Windows.Forms.ToolStripSeparator();
            this.miExit = new System.Windows.Forms.ToolStripMenuItem();
            this.miEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.miRevert = new System.Windows.Forms.ToolStripMenuItem();
            this.miShowAll = new System.Windows.Forms.ToolStripMenuItem();
            this.miSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.miDark = new System.Windows.Forms.ToolStripMenuItem();
            this.miDirection = new System.Windows.Forms.ToolStripMenuItem();
            this.miHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.miHelpTopic = new System.Windows.Forms.ToolStripMenuItem();
            this.miAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblCounts = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblMessage = new System.Windows.Forms.ToolStripStatusLabel();
            this.tableMain = new System.Windows.Forms.TableLayoutPanel();
            this.lvPhotos = new System.Windows.Forms.ListView();
            this.colFile = new System.Windows.Forms.ColumnHeader();
            this.colLat = new System.Windows.Forms.ColumnHeader();
            this.colLon = new System.Windows.Forms.ColumnHeader();
            this.colDir = new System.Windows.Forms.ColumnHeader();
            this.colMod = new System.Windows.Forms.ColumnHeader();
            this.webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            this.tableEditor = new System.Windows.Forms.TableLayoutPanel();
            this.lblFile = new System.Windows.Forms.Label();
            this.lblLat = new System.Windows.Forms.Label();
            this.tbLatitude = new System.Windows.Forms.TextBox();
            this.lblLon = new System.Windows.Forms.Label();
            this.tbLongitude = new System.Windows.Forms.TextBox();
            this.lblAlt = new System.Windows.Forms.Label();
            this.tbAltitude = new System.Windows.Forms.TextBox();
            this.lblDir = new System.Windows.Forms.Label();
            this.tbDirection = new System.Windows.Forms.TextBox();
            this.lblTime = new System.Windows.Forms.Label();
            this.tbGpsTime = new System.Windows.Forms.TextBox();
            this.lblMethod = new System.Windows.Forms.Label();
            this.tbMethod = new System.Windows.Forms.TextBox();
            this.flowButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnRevert = new System.Windows.Forms.Button();
            this.btnCenter = new System.Windows.Forms.Button();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.tableMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.webView)).BeginInit();
            this.tableEditor.SuspendLayout();
            this.flowButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miFile,
            this.miEdit,
            this.miSettings,
            this.miHelp});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1340, 28);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip";
            // 
            // miFile
            // 
            this.miFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miOpenFolder,
            this.miAddFiles,
            this.sep1,
            this.miSaveProject,
            this.miLoadProject,
            this.sep2,
            this.miWriteExif,
            this.sep3,
            this.miExit});
            this.miFile.Name = "miFile";
            this.miFile.Size = new System.Drawing.Size(60, 24);
            this.miFile.Text = "&Файл";
            // 
            // miOpenFolder
            // 
            this.miOpenFolder.Name = "miOpenFolder";
            this.miOpenFolder.Size = new System.Drawing.Size(300, 26);
            this.miOpenFolder.ShortcutKeys = ((System.Windows.Forms.Keys)(Keys.Control | Keys.O));
            this.miOpenFolder.Text = "Открыть папку с фото…";
            this.miOpenFolder.Click += new System.EventHandler(this.miOpenFolder_Click);
            // 
            // miAddFiles
            // 
            this.miAddFiles.Name = "miAddFiles";
            this.miAddFiles.Size = new System.Drawing.Size(300, 26);
            this.miAddFiles.ShortcutKeys = ((System.Windows.Forms.Keys)(Keys.Control | Keys.Shift | Keys.O));
            this.miAddFiles.Text = "Добавить файлы…";
            this.miAddFiles.Click += new System.EventHandler(this.miAddFiles_Click);
            // 
            // sep1
            // 
            this.sep1.Name = "sep1";
            this.sep1.Size = new System.Drawing.Size(300, 6);
            // 
            // miSaveProject
            // 
            this.miSaveProject.Name = "miSaveProject";
            this.miSaveProject.Size = new System.Drawing.Size(300, 26);
            this.miSaveProject.ShortcutKeys = ((System.Windows.Forms.Keys)(Keys.Control | Keys.S));
            this.miSaveProject.Text = "Сохранить состояние (проект)…";
            this.miSaveProject.Click += new System.EventHandler(this.miSaveProject_Click);
            // 
            // miLoadProject
            // 
            this.miLoadProject.Name = "miLoadProject";
            this.miLoadProject.Size = new System.Drawing.Size(300, 26);
            this.miLoadProject.ShortcutKeys = ((System.Windows.Forms.Keys)(Keys.Control | Keys.L));
            this.miLoadProject.Text = "Загрузить состояние (проект)…";
            this.miLoadProject.Click += new System.EventHandler(this.miLoadProject_Click);
            // 
            // sep2
            // 
            this.sep2.Name = "sep2";
            this.sep2.Size = new System.Drawing.Size(300, 6);
            // 
            // miWriteExif
            // 
            this.miWriteExif.Name = "miWriteExif";
            this.miWriteExif.Size = new System.Drawing.Size(300, 26);
            this.miWriteExif.ShortcutKeys = ((System.Windows.Forms.Keys)(Keys.Control | Keys.E));
            this.miWriteExif.Text = "Записать изменения в EXIF";
            this.miWriteExif.Click += new System.EventHandler(this.miWriteExif_Click);
            // 
            // sep3
            // 
            this.sep3.Name = "sep3";
            this.sep3.Size = new System.Drawing.Size(300, 6);
            // 
            // miExit
            // 
            this.miExit.Name = "miExit";
            this.miExit.Size = new System.Drawing.Size(300, 26);
            this.miExit.Text = "Выход";
            this.miExit.Click += new System.EventHandler(this.miExit_Click);
            // 
            // miEdit
            // 
            this.miEdit.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miRevert,
            this.miShowAll});
            this.miEdit.Name = "miEdit";
            this.miEdit.Size = new System.Drawing.Size(60, 24);
            this.miEdit.Text = "&Правка";
            // 
            // miRevert
            // 
            this.miRevert.Name = "miRevert";
            this.miRevert.Size = new System.Drawing.Size(300, 26);
            this.miRevert.ShortcutKeys = ((System.Windows.Forms.Keys)(Keys.Control | Keys.R));
            this.miRevert.Text = "Вернуть исходные координаты";
            this.miRevert.Click += new System.EventHandler(this.miRevert_Click);
            // 
            // miShowAll
            // 
            this.miShowAll.Name = "miShowAll";
            this.miShowAll.Size = new System.Drawing.Size(300, 26);
            this.miShowAll.ShortcutKeys = ((System.Windows.Forms.Keys)(Keys.Control | Keys.D0));
            this.miShowAll.Text = "Показать все фото на карте";
            this.miShowAll.Click += new System.EventHandler(this.miShowAll_Click);
            // 
            // miSettings
            // 
            this.miSettings.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miDark,
            this.miDirection});
            this.miSettings.Name = "miSettings";
            this.miSettings.Size = new System.Drawing.Size(60, 24);
            this.miSettings.Text = "&Настройки";
            // 
            // miDark
            // 
            this.miDark.Name = "miDark";
            this.miDark.Size = new System.Drawing.Size(300, 26);
            this.miDark.ShortcutKeys = ((System.Windows.Forms.Keys)(Keys.Control | Keys.T));
            this.miDark.Text = "Тёмная тема";
            this.miDark.CheckOnClick = true;
            this.miDark.CheckedChanged += new System.EventHandler(this.miDark_CheckedChanged);
            // 
            // miDirection
            // 
            this.miDirection.Name = "miDirection";
            this.miDirection.Size = new System.Drawing.Size(300, 26);
            this.miDirection.Text = "Показывать направление съёмки (стрелки)";
            this.miDirection.CheckOnClick = true;
            this.miDirection.CheckedChanged += new System.EventHandler(this.miDirection_CheckedChanged);
            // 
            // miHelp
            // 
            this.miHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miHelpTopic,
            this.miAbout});
            this.miHelp.Name = "miHelp";
            this.miHelp.Size = new System.Drawing.Size(60, 24);
            this.miHelp.Text = "&Справка";
            // 
            // miHelpTopic
            // 
            this.miHelpTopic.Name = "miHelpTopic";
            this.miHelpTopic.Size = new System.Drawing.Size(300, 26);
            this.miHelpTopic.ShortcutKeys = ((System.Windows.Forms.Keys)(Keys.F1));
            this.miHelpTopic.Text = "Справка по управлению";
            this.miHelpTopic.Click += new System.EventHandler(this.miHelpTopic_Click);
            // 
            // miAbout
            // 
            this.miAbout.Name = "miAbout";
            this.miAbout.Size = new System.Drawing.Size(300, 26);
            this.miAbout.Text = "О программе";
            this.miAbout.Click += new System.EventHandler(this.miAbout_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblCounts,
            this.lblMessage});
            this.statusStrip.Location = new System.Drawing.Point(0, 773);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1340, 26);
            this.statusStrip.TabIndex = 1;
            // 
            // lblCounts
            // 
            this.lblCounts.Name = "lblCounts";
            this.lblCounts.Size = new System.Drawing.Size(0, 20);
            // 
            // lblMessage
            // 
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(1325, 20);
            this.lblMessage.Spring = true;
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableMain
            // 
            this.tableMain.ColumnCount = 3;
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 340F));
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 310F));
            this.tableMain.Controls.Add(this.lvPhotos, 0, 0);
            this.tableMain.Controls.Add(this.webView, 1, 0);
            this.tableMain.Controls.Add(this.tableEditor, 2, 0);
            this.tableMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableMain.Location = new System.Drawing.Point(0, 28);
            this.tableMain.Name = "tableMain";
            this.tableMain.RowCount = 1;
            this.tableMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableMain.Size = new System.Drawing.Size(1340, 745);
            this.tableMain.TabIndex = 2;
            // 
            // lvPhotos
            // 
            this.lvPhotos.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colFile,
            this.colLat,
            this.colLon,
            this.colDir,
            this.colMod});
            this.lvPhotos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvPhotos.FullRowSelect = true;
            this.lvPhotos.GridLines = true;
            this.lvPhotos.HideSelection = false;
            this.lvPhotos.Location = new System.Drawing.Point(3, 3);
            this.lvPhotos.MultiSelect = false;
            this.lvPhotos.Name = "lvPhotos";
            this.lvPhotos.Size = new System.Drawing.Size(334, 739);
            this.lvPhotos.TabIndex = 0;
            this.lvPhotos.UseCompatibleStateImageBehavior = false;
            this.lvPhotos.View = System.Windows.Forms.View.Details;
            this.lvPhotos.SelectedIndexChanged += new System.EventHandler(this.lvPhotos_SelectedIndexChanged);
            this.lvPhotos.DoubleClick += new System.EventHandler(this.lvPhotos_DoubleClick);
            this.lvPhotos.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lvPhotos_KeyDown);
            // 
            // colFile
            // 
            this.colFile.Text = "Файл";
            this.colFile.Width = 115;
            // 
            // colLat
            // 
            this.colLat.Text = "Широта";
            this.colLat.Width = 72;
            // 
            // colLon
            // 
            this.colLon.Text = "Долгота";
            this.colLon.Width = 72;
            // 
            // colDir
            // 
            this.colDir.Text = "Азим.";
            this.colDir.Width = 48;
            // 
            // colMod
            // 
            this.colMod.Text = "*";
            this.colMod.Width = 22;
            // 
            // webView
            // 
            this.webView.AllowExternalDrop = true;
            this.webView.CreationProperties = null;
            this.webView.DefaultBackgroundColor = System.Drawing.Color.White;
            this.webView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webView.Location = new System.Drawing.Point(343, 3);
            this.webView.Name = "webView";
            this.webView.Size = new System.Drawing.Size(684, 739);
            this.webView.TabIndex = 1;
            this.webView.ZoomFactor = 1D;
            // 
            // tableEditor
            // 
            this.tableEditor.AutoScroll = true;
            this.tableEditor.ColumnCount = 2;
            this.tableEditor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tableEditor.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableEditor.Controls.Add(this.lblFile, 0, 0);
            this.tableEditor.Controls.Add(this.lblLat, 0, 1);
            this.tableEditor.Controls.Add(this.tbLatitude, 1, 1);
            this.tableEditor.Controls.Add(this.lblLon, 0, 2);
            this.tableEditor.Controls.Add(this.tbLongitude, 1, 2);
            this.tableEditor.Controls.Add(this.lblAlt, 0, 3);
            this.tableEditor.Controls.Add(this.tbAltitude, 1, 3);
            this.tableEditor.Controls.Add(this.lblDir, 0, 4);
            this.tableEditor.Controls.Add(this.tbDirection, 1, 4);
            this.tableEditor.Controls.Add(this.lblTime, 0, 5);
            this.tableEditor.Controls.Add(this.tbGpsTime, 1, 5);
            this.tableEditor.Controls.Add(this.lblMethod, 0, 6);
            this.tableEditor.Controls.Add(this.tbMethod, 1, 6);
            this.tableEditor.Controls.Add(this.flowButtons, 0, 7);
            this.tableEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableEditor.Location = new System.Drawing.Point(1033, 3);
            this.tableEditor.Name = "tableEditor";
            this.tableEditor.Padding = new System.Windows.Forms.Padding(8);
            this.tableEditor.RowCount = 9;
            this.tableEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableEditor.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableEditor.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableEditor.Size = new System.Drawing.Size(304, 739);
            this.tableEditor.TabIndex = 2;
            // 
            // lblFile
            // 
            this.lblFile.AutoEllipsis = true;
            this.tableEditor.SetColumnSpan(this.lblFile, 2);
            this.lblFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFile.Location = new System.Drawing.Point(11, 8);
            this.lblFile.Name = "lblFile";
            this.lblFile.Size = new System.Drawing.Size(282, 24);
            this.lblFile.TabIndex = 0;
            this.lblFile.Text = "Фото не выбрано";
            // 
            // lblLat
            // 
            this.lblLat.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLat.AutoSize = true;
            this.lblLat.Location = new System.Drawing.Point(11, 40);
            this.lblLat.Margin = new System.Windows.Forms.Padding(0, 7, 0, 7);
            this.lblLat.Name = "lblLat";
            this.lblLat.Size = new System.Drawing.Size(90, 20);
            this.lblLat.TabIndex = 2;
            this.lblLat.Text = "Широта";
            // 
            // tbLatitude
            // 
            this.tbLatitude.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbLatitude.Location = new System.Drawing.Point(123, 37);
            this.tbLatitude.Name = "tbLatitude";
            this.tbLatitude.Size = new System.Drawing.Size(170, 27);
            this.tbLatitude.TabIndex = 3;
            // 
            // lblLon
            // 
            this.lblLon.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblLon.AutoSize = true;
            this.lblLon.Location = new System.Drawing.Point(11, 74);
            this.lblLon.Margin = new System.Windows.Forms.Padding(0, 7, 0, 7);
            this.lblLon.Name = "lblLon";
            this.lblLon.Size = new System.Drawing.Size(90, 20);
            this.lblLon.TabIndex = 4;
            this.lblLon.Text = "Долгота";
            // 
            // tbLongitude
            // 
            this.tbLongitude.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbLongitude.Location = new System.Drawing.Point(123, 71);
            this.tbLongitude.Name = "tbLongitude";
            this.tbLongitude.Size = new System.Drawing.Size(170, 27);
            this.tbLongitude.TabIndex = 5;
            // 
            // lblAlt
            // 
            this.lblAlt.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblAlt.AutoSize = true;
            this.lblAlt.Location = new System.Drawing.Point(11, 108);
            this.lblAlt.Margin = new System.Windows.Forms.Padding(0, 7, 0, 7);
            this.lblAlt.Name = "lblAlt";
            this.lblAlt.Size = new System.Drawing.Size(90, 20);
            this.lblAlt.TabIndex = 6;
            this.lblAlt.Text = "Высота, м";
            // 
            // tbAltitude
            // 
            this.tbAltitude.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbAltitude.Location = new System.Drawing.Point(123, 105);
            this.tbAltitude.Name = "tbAltitude";
            this.tbAltitude.Size = new System.Drawing.Size(170, 27);
            this.tbAltitude.TabIndex = 7;
            // 
            // lblDir
            // 
            this.lblDir.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDir.AutoSize = true;
            this.lblDir.Location = new System.Drawing.Point(11, 142);
            this.lblDir.Margin = new System.Windows.Forms.Padding(0, 7, 0, 7);
            this.lblDir.Name = "lblDir";
            this.lblDir.Size = new System.Drawing.Size(90, 20);
            this.lblDir.TabIndex = 8;
            this.lblDir.Text = "Направление, °";
            // 
            // tbDirection
            // 
            this.tbDirection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbDirection.Location = new System.Drawing.Point(123, 139);
            this.tbDirection.Name = "tbDirection";
            this.tbDirection.Size = new System.Drawing.Size(170, 27);
            this.tbDirection.TabIndex = 9;
            // 
            // lblTime
            // 
            this.lblTime.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(11, 176);
            this.lblTime.Margin = new System.Windows.Forms.Padding(0, 7, 0, 7);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(90, 20);
            this.lblTime.TabIndex = 10;
            this.lblTime.Text = "Время GPS (UTC)";
            // 
            // tbGpsTime
            // 
            this.tbGpsTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbGpsTime.Location = new System.Drawing.Point(123, 173);
            this.tbGpsTime.Name = "tbGpsTime";
            this.tbGpsTime.Size = new System.Drawing.Size(170, 27);
            this.tbGpsTime.TabIndex = 11;
            // 
            // lblMethod
            // 
            this.lblMethod.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMethod.AutoSize = true;
            this.lblMethod.Location = new System.Drawing.Point(11, 210);
            this.lblMethod.Margin = new System.Windows.Forms.Padding(0, 7, 0, 7);
            this.lblMethod.Name = "lblMethod";
            this.lblMethod.Size = new System.Drawing.Size(90, 20);
            this.lblMethod.TabIndex = 12;
            this.lblMethod.Text = "Способ";
            // 
            // tbMethod
            // 
            this.tbMethod.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbMethod.Location = new System.Drawing.Point(123, 207);
            this.tbMethod.Name = "tbMethod";
            this.tbMethod.Size = new System.Drawing.Size(170, 27);
            this.tbMethod.TabIndex = 13;
            // 
            // flowButtons
            // 
            this.flowButtons.AutoSize = true;
            this.tableEditor.SetColumnSpan(this.flowButtons, 2);
            this.flowButtons.Controls.Add(this.btnApply);
            this.flowButtons.Controls.Add(this.btnRevert);
            this.flowButtons.Controls.Add(this.btnCenter);
            this.flowButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowButtons.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowButtons.Location = new System.Drawing.Point(11, 320);
            this.flowButtons.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.flowButtons.Name = "flowButtons";
            this.flowButtons.Size = new System.Drawing.Size(282, 97);
            this.flowButtons.TabIndex = 13;
            this.flowButtons.WrapContents = false;
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(3, 3);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(270, 30);
            this.btnApply.TabIndex = 0;
            this.btnApply.Text = "Применить";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnRevert
            // 
            this.btnRevert.Location = new System.Drawing.Point(3, 36);
            this.btnRevert.Name = "btnRevert";
            this.btnRevert.Size = new System.Drawing.Size(270, 30);
            this.btnRevert.TabIndex = 1;
            this.btnRevert.Text = "Вернуть исходное";
            this.btnRevert.UseVisualStyleBackColor = true;
            this.btnRevert.Click += new System.EventHandler(this.btnRevert_Click);
            // 
            // btnCenter
            // 
            this.btnCenter.Location = new System.Drawing.Point(3, 69);
            this.btnCenter.Name = "btnCenter";
            this.btnCenter.Size = new System.Drawing.Size(270, 30);
            this.btnCenter.TabIndex = 2;
            this.btnCenter.Text = "В центр карты";
            this.btnCenter.UseVisualStyleBackColor = true;
            this.btnCenter.Click += new System.EventHandler(this.btnCenter_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1340, 799);
            this.Controls.Add(this.tableMain);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PhotoGeoEditor — геопозиция фотографий на карте";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.AcceptButton = this.btnApply;
            this.toolTip.SetToolTip(this.tbLatitude, "Градусы, например 55.753900 (минус — южное полушарие)");
            this.toolTip.SetToolTip(this.tbLongitude, "Градусы, например 37.620800 (минус — западное полушарие)");
            this.toolTip.SetToolTip(this.tbDirection, "Азимут камеры 0..360, по часовой стрелке от севера");
            this.toolTip.SetToolTip(this.tbGpsTime, "Формат: 2026-11-18 09:30:00 (UTC)");
            this.toolTip.SetToolTip(this.tbMethod, "GPS, WLAN, MANUAL ...");
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.tableMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.webView)).EndInit();
            this.tableEditor.ResumeLayout(false);
            this.tableEditor.PerformLayout();
            this.flowButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem miFile;
        private System.Windows.Forms.ToolStripMenuItem miOpenFolder;
        private System.Windows.Forms.ToolStripMenuItem miAddFiles;
        private System.Windows.Forms.ToolStripSeparator sep1;
        private System.Windows.Forms.ToolStripMenuItem miSaveProject;
        private System.Windows.Forms.ToolStripMenuItem miLoadProject;
        private System.Windows.Forms.ToolStripSeparator sep2;
        private System.Windows.Forms.ToolStripMenuItem miWriteExif;
        private System.Windows.Forms.ToolStripSeparator sep3;
        private System.Windows.Forms.ToolStripMenuItem miExit;
        private System.Windows.Forms.ToolStripMenuItem miEdit;
        private System.Windows.Forms.ToolStripMenuItem miRevert;
        private System.Windows.Forms.ToolStripMenuItem miShowAll;
        private System.Windows.Forms.ToolStripMenuItem miSettings;
        private System.Windows.Forms.ToolStripMenuItem miDark;
        private System.Windows.Forms.ToolStripMenuItem miDirection;
        private System.Windows.Forms.ToolStripMenuItem miHelp;
        private System.Windows.Forms.ToolStripMenuItem miHelpTopic;
        private System.Windows.Forms.ToolStripMenuItem miAbout;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblCounts;
        private System.Windows.Forms.ToolStripStatusLabel lblMessage;
        private System.Windows.Forms.TableLayoutPanel tableMain;
        private System.Windows.Forms.ListView lvPhotos;
        private System.Windows.Forms.ColumnHeader colFile;
        private System.Windows.Forms.ColumnHeader colLat;
        private System.Windows.Forms.ColumnHeader colLon;
        private System.Windows.Forms.ColumnHeader colDir;
        private System.Windows.Forms.ColumnHeader colMod;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
        private System.Windows.Forms.TableLayoutPanel tableEditor;
        private System.Windows.Forms.Label lblFile;
        private System.Windows.Forms.Label lblLat;
        private System.Windows.Forms.TextBox tbLatitude;
        private System.Windows.Forms.Label lblLon;
        private System.Windows.Forms.TextBox tbLongitude;
        private System.Windows.Forms.Label lblAlt;
        private System.Windows.Forms.TextBox tbAltitude;
        private System.Windows.Forms.Label lblDir;
        private System.Windows.Forms.TextBox tbDirection;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.TextBox tbGpsTime;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.TextBox tbMethod;
        private System.Windows.Forms.FlowLayoutPanel flowButtons;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnRevert;
        private System.Windows.Forms.Button btnCenter;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
