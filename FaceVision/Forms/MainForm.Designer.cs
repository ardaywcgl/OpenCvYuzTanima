namespace FaceVision.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.pnlTopBar = new System.Windows.Forms.Panel();
        this.lblSubtitle = new System.Windows.Forms.Label();
        this.lblTitle = new System.Windows.Forms.Label();
        this.pnlVideoContainer = new System.Windows.Forms.Panel();
        this.pictureBoxCamera = new System.Windows.Forms.PictureBox();
        this.pnlRightSidebar = new System.Windows.Forms.Panel();
        this.grpStats = new System.Windows.Forms.GroupBox();
        this.lblLatencyVal = new System.Windows.Forms.Label();
        this.lblLatency = new System.Windows.Forms.Label();
        this.lblEyesCountVal = new System.Windows.Forms.Label();
        this.lblEyesCount = new System.Windows.Forms.Label();
        this.lblFacesCountVal = new System.Windows.Forms.Label();
        this.lblFacesCount = new System.Windows.Forms.Label();
        this.lblFpsVal = new System.Windows.Forms.Label();
        this.lblFps = new System.Windows.Forms.Label();
        this.lblResolutionVal = new System.Windows.Forms.Label();
        this.lblResolution = new System.Windows.Forms.Label();
        this.grpSettings = new System.Windows.Forms.GroupBox();
        this.chkShowLabels = new System.Windows.Forms.CheckBox();
        this.cmbBoxColor = new System.Windows.Forms.ComboBox();
        this.lblBoxColor = new System.Windows.Forms.Label();
        this.cmbFilter = new System.Windows.Forms.ComboBox();
        this.lblFilter = new System.Windows.Forms.Label();
        this.numMinNeighbors = new System.Windows.Forms.NumericUpDown();
        this.lblMinNeighbors = new System.Windows.Forms.Label();
        this.chkEyeDetection = new System.Windows.Forms.CheckBox();
        this.chkFaceDetection = new System.Windows.Forms.CheckBox();
        this.grpControls = new System.Windows.Forms.GroupBox();
        this.btnOpenFolder = new System.Windows.Forms.Button();
        this.btnSnapshot = new System.Windows.Forms.Button();
        this.btnStop = new System.Windows.Forms.Button();
        this.btnStart = new System.Windows.Forms.Button();
        this.statusStrip = new System.Windows.Forms.StatusStrip();
        this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
        this.pnlTopBar.SuspendLayout();
        this.pnlVideoContainer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCamera)).BeginInit();
        this.pnlRightSidebar.SuspendLayout();
        this.grpStats.SuspendLayout();
        this.grpSettings.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numMinNeighbors)).BeginInit();
        this.grpControls.SuspendLayout();
        this.statusStrip.SuspendLayout();
        this.SuspendLayout();
        // 
        // pnlTopBar
        // 
        this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(24)))), ((int)(((byte)(36)))));
        this.pnlTopBar.Controls.Add(this.lblSubtitle);
        this.pnlTopBar.Controls.Add(this.lblTitle);
        this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
        this.pnlTopBar.Name = "pnlTopBar";
        this.pnlTopBar.Size = new System.Drawing.Size(1084, 60);
        this.pnlTopBar.TabIndex = 0;
        // 
        // lblSubtitle
        // 
        this.lblSubtitle.AutoSize = true;
        this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
        this.lblSubtitle.Location = new System.Drawing.Point(22, 34);
        this.lblSubtitle.Name = "lblSubtitle";
        this.lblSubtitle.Size = new System.Drawing.Size(370, 15);
        this.lblSubtitle.TabIndex = 1;
        this.lblSubtitle.Text = "Real-Time Computer Vision & Haar Cascade Detection Engine (.NET 9)";
        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(220)))), ((int)(((byte)(130)))));
        this.lblTitle.Location = new System.Drawing.Point(20, 9);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(248, 25);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "⚡ FaceVision Studio Pro";
        // 
        // pnlVideoContainer
        // 
        this.pnlVideoContainer.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.pnlVideoContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(20)))), ((int)(((byte)(28)))));
        this.pnlVideoContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pnlVideoContainer.Controls.Add(this.pictureBoxCamera);
        this.pnlVideoContainer.Location = new System.Drawing.Point(12, 70);
        this.pnlVideoContainer.Name = "pnlVideoContainer";
        this.pnlVideoContainer.Padding = new System.Windows.Forms.Padding(6);
        this.pnlVideoContainer.Size = new System.Drawing.Size(730, 508);
        this.pnlVideoContainer.TabIndex = 1;
        // 
        // pictureBoxCamera
        // 
        this.pictureBoxCamera.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(14)))), ((int)(((byte)(20)))));
        this.pictureBoxCamera.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pictureBoxCamera.Location = new System.Drawing.Point(6, 6);
        this.pictureBoxCamera.Name = "pictureBoxCamera";
        this.pictureBoxCamera.Size = new System.Drawing.Size(716, 494);
        this.pictureBoxCamera.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.pictureBoxCamera.TabIndex = 0;
        this.pictureBoxCamera.TabStop = false;
        // 
        // pnlRightSidebar
        // 
        this.pnlRightSidebar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.pnlRightSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(29)))), ((int)(((byte)(43)))));
        this.pnlRightSidebar.Controls.Add(this.grpStats);
        this.pnlRightSidebar.Controls.Add(this.grpSettings);
        this.pnlRightSidebar.Controls.Add(this.grpControls);
        this.pnlRightSidebar.Location = new System.Drawing.Point(752, 70);
        this.pnlRightSidebar.Name = "pnlRightSidebar";
        this.pnlRightSidebar.Padding = new System.Windows.Forms.Padding(10);
        this.pnlRightSidebar.Size = new System.Drawing.Size(320, 508);
        this.pnlRightSidebar.TabIndex = 2;
        // 
        // grpStats
        // 
        this.grpStats.Controls.Add(this.lblLatencyVal);
        this.grpStats.Controls.Add(this.lblLatency);
        this.grpStats.Controls.Add(this.lblEyesCountVal);
        this.grpStats.Controls.Add(this.lblEyesCount);
        this.grpStats.Controls.Add(this.lblFacesCountVal);
        this.grpStats.Controls.Add(this.lblFacesCount);
        this.grpStats.Controls.Add(this.lblFpsVal);
        this.grpStats.Controls.Add(this.lblFps);
        this.grpStats.Controls.Add(this.lblResolutionVal);
        this.grpStats.Controls.Add(this.lblResolution);
        this.grpStats.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpStats.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.grpStats.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
        this.grpStats.Location = new System.Drawing.Point(10, 342);
        this.grpStats.Name = "grpStats";
        this.grpStats.Size = new System.Drawing.Size(300, 156);
        this.grpStats.TabIndex = 2;
        this.grpStats.TabStop = false;
        this.grpStats.Text = "📊 Canlı Performans ve İstatistikler";
        // 
        // lblLatencyVal
        // 
        this.lblLatencyVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblLatencyVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
        this.lblLatencyVal.Location = new System.Drawing.Point(160, 95);
        this.lblLatencyVal.Name = "lblLatencyVal";
        this.lblLatencyVal.Size = new System.Drawing.Size(120, 15);
        this.lblLatencyVal.TabIndex = 9;
        this.lblLatencyVal.Text = "0.0 ms";
        this.lblLatencyVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // lblLatency
        // 
        this.lblLatency.AutoSize = true;
        this.lblLatency.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblLatency.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
        this.lblLatency.Location = new System.Drawing.Point(12, 95);
        this.lblLatency.Name = "lblLatency";
        this.lblLatency.Size = new System.Drawing.Size(81, 15);
        this.lblLatency.TabIndex = 8;
        this.lblLatency.Text = "İşlem Süresi:";
        // 
        // lblEyesCountVal
        // 
        this.lblEyesCountVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblEyesCountVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(189)))), ((int)(((byte)(248)))));
        this.lblEyesCountVal.Location = new System.Drawing.Point(160, 72);
        this.lblEyesCountVal.Name = "lblEyesCountVal";
        this.lblEyesCountVal.Size = new System.Drawing.Size(120, 15);
        this.lblEyesCountVal.TabIndex = 7;
        this.lblEyesCountVal.Text = "0 Göz";
        this.lblEyesCountVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // lblEyesCount
        // 
        this.lblEyesCount.AutoSize = true;
        this.lblEyesCount.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblEyesCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
        this.lblEyesCount.Location = new System.Drawing.Point(12, 72);
        this.lblEyesCount.Name = "lblEyesCount";
        this.lblEyesCount.Size = new System.Drawing.Size(80, 15);
        this.lblEyesCount.TabIndex = 6;
        this.lblEyesCount.Text = "Tespitli Göz:";
        // 
        // lblFacesCountVal
        // 
        this.lblFacesCountVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblFacesCountVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(220)))), ((int)(((byte)(130)))));
        this.lblFacesCountVal.Location = new System.Drawing.Point(160, 49);
        this.lblFacesCountVal.Name = "lblFacesCountVal";
        this.lblFacesCountVal.Size = new System.Drawing.Size(120, 15);
        this.lblFacesCountVal.TabIndex = 5;
        this.lblFacesCountVal.Text = "0 Yüz";
        this.lblFacesCountVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // lblFacesCount
        // 
        this.lblFacesCount.AutoSize = true;
        this.lblFacesCount.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblFacesCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
        this.lblFacesCount.Location = new System.Drawing.Point(12, 49);
        this.lblFacesCount.Name = "lblFacesCount";
        this.lblFacesCount.Size = new System.Drawing.Size(78, 15);
        this.lblFacesCount.TabIndex = 4;
        this.lblFacesCount.Text = "Tespitli Yüz:";
        // 
        // lblFpsVal
        // 
        this.lblFpsVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblFpsVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(220)))), ((int)(((byte)(130)))));
        this.lblFpsVal.Location = new System.Drawing.Point(160, 26);
        this.lblFpsVal.Name = "lblFpsVal";
        this.lblFpsVal.Size = new System.Drawing.Size(120, 15);
        this.lblFpsVal.TabIndex = 3;
        this.lblFpsVal.Text = "0.0 FPS";
        this.lblFpsVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // lblFps
        // 
        this.lblFps.AutoSize = true;
        this.lblFps.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblFps.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
        this.lblFps.Location = new System.Drawing.Point(12, 26);
        this.lblFps.Name = "lblFps";
        this.lblFps.Size = new System.Drawing.Size(59, 15);
        this.lblFps.TabIndex = 2;
        this.lblFps.Text = "Kare Hızı:";
        // 
        // lblResolutionVal
        // 
        this.lblResolutionVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblResolutionVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
        this.lblResolutionVal.Location = new System.Drawing.Point(160, 118);
        this.lblResolutionVal.Name = "lblResolutionVal";
        this.lblResolutionVal.Size = new System.Drawing.Size(120, 15);
        this.lblResolutionVal.TabIndex = 1;
        this.lblResolutionVal.Text = "-";
        this.lblResolutionVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // lblResolution
        // 
        this.lblResolution.AutoSize = true;
        this.lblResolution.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblResolution.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
        this.lblResolution.Location = new System.Drawing.Point(12, 118);
        this.lblResolution.Name = "lblResolution";
        this.lblResolution.Size = new System.Drawing.Size(73, 15);
        this.lblResolution.TabIndex = 0;
        this.lblResolution.Text = "Çözünürlük:";
        // 
        // grpSettings
        // 
        this.grpSettings.Controls.Add(this.chkShowLabels);
        this.grpSettings.Controls.Add(this.cmbBoxColor);
        this.grpSettings.Controls.Add(this.lblBoxColor);
        this.grpSettings.Controls.Add(this.cmbFilter);
        this.grpSettings.Controls.Add(this.lblFilter);
        this.grpSettings.Controls.Add(this.numMinNeighbors);
        this.grpSettings.Controls.Add(this.lblMinNeighbors);
        this.grpSettings.Controls.Add(this.chkEyeDetection);
        this.grpSettings.Controls.Add(this.chkFaceDetection);
        this.grpSettings.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpSettings.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.grpSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
        this.grpSettings.Location = new System.Drawing.Point(10, 142);
        this.grpSettings.Name = "grpSettings";
        this.grpSettings.Size = new System.Drawing.Size(300, 200);
        this.grpSettings.TabIndex = 1;
        this.grpSettings.TabStop = false;
        this.grpSettings.Text = "⚙️ Algılama ve Görüntü Ayarları";
        // 
        // chkShowLabels
        // 
        this.chkShowLabels.AutoSize = true;
        this.chkShowLabels.Checked = true;
        this.chkShowLabels.CheckState = System.Windows.Forms.CheckState.Checked;
        this.chkShowLabels.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.chkShowLabels.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
        this.chkShowLabels.Location = new System.Drawing.Point(15, 75);
        this.chkShowLabels.Name = "chkShowLabels";
        this.chkShowLabels.Size = new System.Drawing.Size(161, 19);
        this.chkShowLabels.TabIndex = 8;
        this.chkShowLabels.Text = "Nesne Etiketlerini Göster";
        this.chkShowLabels.UseVisualStyleBackColor = true;
        // 
        // cmbBoxColor
        // 
        this.cmbBoxColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(20)))), ((int)(((byte)(28)))));
        this.cmbBoxColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbBoxColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.cmbBoxColor.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.cmbBoxColor.ForeColor = System.Drawing.Color.White;
        this.cmbBoxColor.FormattingEnabled = true;
        this.cmbBoxColor.Items.AddRange(new object[] {
            "Neon Yeşil",
            "Neon Mavi",
            "Parlak Kırmızı",
            "Sarı",
            "Beyaz"});
        this.cmbBoxColor.Location = new System.Drawing.Point(135, 163);
        this.cmbBoxColor.Name = "cmbBoxColor";
        this.cmbBoxColor.Size = new System.Drawing.Size(150, 23);
        this.cmbBoxColor.TabIndex = 7;
        // 
        // lblBoxColor
        // 
        this.lblBoxColor.AutoSize = true;
        this.lblBoxColor.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblBoxColor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
        this.lblBoxColor.Location = new System.Drawing.Point(12, 167);
        this.lblBoxColor.Name = "lblBoxColor";
        this.lblBoxColor.Size = new System.Drawing.Size(73, 15);
        this.lblBoxColor.TabIndex = 6;
        this.lblBoxColor.Text = "Kutu Rengi:";
        // 
        // cmbFilter
        // 
        this.cmbFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(20)))), ((int)(((byte)(28)))));
        this.cmbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.cmbFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.cmbFilter.ForeColor = System.Drawing.Color.White;
        this.cmbFilter.FormattingEnabled = true;
        this.cmbFilter.Items.AddRange(new object[] {
            "Normal (RGB)",
            "Gri Tonlama",
            "Canny Kenar Tespiti",
            "Gaussian Blur",
            "Sepia"});
        this.cmbFilter.Location = new System.Drawing.Point(135, 133);
        this.cmbFilter.Name = "cmbFilter";
        this.cmbFilter.Size = new System.Drawing.Size(150, 23);
        this.cmbFilter.TabIndex = 5;
        // 
        // lblFilter
        // 
        this.lblFilter.AutoSize = true;
        this.lblFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
        this.lblFilter.Location = new System.Drawing.Point(12, 137);
        this.lblFilter.Name = "lblFilter";
        this.lblFilter.Size = new System.Drawing.Size(89, 15);
        this.lblFilter.TabIndex = 4;
        this.lblFilter.Text = "Görüntü Filtresi:";
        // 
        // numMinNeighbors
        // 
        this.numMinNeighbors.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(20)))), ((int)(((byte)(28)))));
        this.numMinNeighbors.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.numMinNeighbors.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.numMinNeighbors.ForeColor = System.Drawing.Color.White;
        this.numMinNeighbors.Location = new System.Drawing.Point(195, 102);
        this.numMinNeighbors.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
        this.numMinNeighbors.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
        this.numMinNeighbors.Name = "numMinNeighbors";
        this.numMinNeighbors.Size = new System.Drawing.Size(90, 23);
        this.numMinNeighbors.TabIndex = 3;
        this.numMinNeighbors.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
        // 
        // lblMinNeighbors
        // 
        this.lblMinNeighbors.AutoSize = true;
        this.lblMinNeighbors.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblMinNeighbors.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
        this.lblMinNeighbors.Location = new System.Drawing.Point(12, 104);
        this.lblMinNeighbors.Name = "lblMinNeighbors";
        this.lblMinNeighbors.Size = new System.Drawing.Size(126, 15);
        this.lblMinNeighbors.TabIndex = 2;
        this.lblMinNeighbors.Text = "Hassasiyet (Neighbors):";
        // 
        // chkEyeDetection
        // 
        this.chkEyeDetection.AutoSize = true;
        this.chkEyeDetection.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.chkEyeDetection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
        this.chkEyeDetection.Location = new System.Drawing.Point(15, 50);
        this.chkEyeDetection.Name = "chkEyeDetection";
        this.chkEyeDetection.Size = new System.Drawing.Size(175, 19);
        this.chkEyeDetection.TabIndex = 1;
        this.chkEyeDetection.Text = "Göz Tespiti (Eye Tracking)";
        this.chkEyeDetection.UseVisualStyleBackColor = true;
        // 
        // chkFaceDetection
        // 
        this.chkFaceDetection.AutoSize = true;
        this.chkFaceDetection.Checked = true;
        this.chkFaceDetection.CheckState = System.Windows.Forms.CheckState.Checked;
        this.chkFaceDetection.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.chkFaceDetection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
        this.chkFaceDetection.Location = new System.Drawing.Point(15, 25);
        this.chkFaceDetection.Name = "chkFaceDetection";
        this.chkFaceDetection.Size = new System.Drawing.Size(183, 19);
        this.chkFaceDetection.TabIndex = 0;
        this.chkFaceDetection.Text = "Yüz Tespiti (Frontal Cascade)";
        this.chkFaceDetection.UseVisualStyleBackColor = true;
        // 
        // grpControls
        // 
        this.grpControls.Controls.Add(this.btnOpenFolder);
        this.grpControls.Controls.Add(this.btnSnapshot);
        this.grpControls.Controls.Add(this.btnStop);
        this.grpControls.Controls.Add(this.btnStart);
        this.grpControls.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpControls.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.grpControls.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
        this.grpControls.Location = new System.Drawing.Point(10, 10);
        this.grpControls.Name = "grpControls";
        this.grpControls.Size = new System.Drawing.Size(300, 132);
        this.grpControls.TabIndex = 0;
        this.grpControls.TabStop = false;
        this.grpControls.Text = "🎮 Kamera Kontrolleri";
        // 
        // btnOpenFolder
        // 
        this.btnOpenFolder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
        this.btnOpenFolder.FlatAppearance.BorderSize = 0;
        this.btnOpenFolder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnOpenFolder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnOpenFolder.ForeColor = System.Drawing.Color.White;
        this.btnOpenFolder.Location = new System.Drawing.Point(155, 80);
        this.btnOpenFolder.Name = "btnOpenFolder";
        this.btnOpenFolder.Size = new System.Drawing.Size(130, 36);
        this.btnOpenFolder.TabIndex = 3;
        this.btnOpenFolder.Text = "📁 Klasörü Aç";
        this.btnOpenFolder.UseVisualStyleBackColor = false;
        // 
        // btnSnapshot
        // 
        this.btnSnapshot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(116)))), ((int)(((byte)(144)))));
        this.btnSnapshot.Enabled = false;
        this.btnSnapshot.FlatAppearance.BorderSize = 0;
        this.btnSnapshot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSnapshot.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnSnapshot.ForeColor = System.Drawing.Color.White;
        this.btnSnapshot.Location = new System.Drawing.Point(15, 80);
        this.btnSnapshot.Name = "btnSnapshot";
        this.btnSnapshot.Size = new System.Drawing.Size(130, 36);
        this.btnSnapshot.TabIndex = 2;
        this.btnSnapshot.Text = "📸 Fotoğraf Çek";
        this.btnSnapshot.UseVisualStyleBackColor = false;
        // 
        // btnStop
        // 
        this.btnStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(18)))), ((int)(((byte)(60)))));
        this.btnStop.Enabled = false;
        this.btnStop.FlatAppearance.BorderSize = 0;
        this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnStop.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnStop.ForeColor = System.Drawing.Color.White;
        this.btnStop.Location = new System.Drawing.Point(155, 30);
        this.btnStop.Name = "btnStop";
        this.btnStop.Size = new System.Drawing.Size(130, 38);
        this.btnStop.TabIndex = 1;
        this.btnStop.Text = "⏹ Durdur";
        this.btnStop.UseVisualStyleBackColor = false;
        // 
        // btnStart
        // 
        this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
        this.btnStart.FlatAppearance.BorderSize = 0;
        this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnStart.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnStart.ForeColor = System.Drawing.Color.White;
        this.btnStart.Location = new System.Drawing.Point(15, 30);
        this.btnStart.Name = "btnStart";
        this.btnStart.Size = new System.Drawing.Size(130, 38);
        this.btnStart.TabIndex = 0;
        this.btnStart.Text = "▶ Başlat";
        this.btnStart.UseVisualStyleBackColor = false;
        // 
        // statusStrip
        // 
        this.statusStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(20)))), ((int)(((byte)(28)))));
        this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus});
        this.statusStrip.Location = new System.Drawing.Point(0, 589);
        this.statusStrip.Name = "statusStrip";
        this.statusStrip.Size = new System.Drawing.Size(1084, 22);
        this.statusStrip.TabIndex = 3;
        // 
        // lblStatus
        // 
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(117, 17);
        this.lblStatus.Text = "Sistem Hazır. Başlat'a tıklayın.";
        // 
        // MainForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(11)))), ((int)(((byte)(15)))), ((int)(((byte)(23)))));
        this.ClientSize = new System.Drawing.Size(1084, 611);
        this.Controls.Add(this.statusStrip);
        this.Controls.Add(this.pnlRightSidebar);
        this.Controls.Add(this.pnlVideoContainer);
        this.Controls.Add(this.pnlTopBar);
        this.MinimumSize = new System.Drawing.Size(950, 580);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "FaceVision Studio Pro - Gerçek Zamanlı Yüz & Göz Algılama";
        this.pnlTopBar.ResumeLayout(false);
        this.pnlTopBar.PerformLayout();
        this.pnlVideoContainer.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCamera)).EndInit();
        this.pnlRightSidebar.ResumeLayout(false);
        this.grpStats.ResumeLayout(false);
        this.grpStats.PerformLayout();
        this.grpSettings.ResumeLayout(false);
        this.grpSettings.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numMinNeighbors)).EndInit();
        this.grpControls.ResumeLayout(false);
        this.statusStrip.ResumeLayout(false);
        this.statusStrip.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Panel pnlTopBar;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSubtitle;
    private System.Windows.Forms.Panel pnlVideoContainer;
    private System.Windows.Forms.PictureBox pictureBoxCamera;
    private System.Windows.Forms.Panel pnlRightSidebar;
    private System.Windows.Forms.GroupBox grpControls;
    private System.Windows.Forms.Button btnStart;
    private System.Windows.Forms.Button btnStop;
    private System.Windows.Forms.Button btnSnapshot;
    private System.Windows.Forms.Button btnOpenFolder;
    private System.Windows.Forms.GroupBox grpSettings;
    private System.Windows.Forms.CheckBox chkFaceDetection;
    private System.Windows.Forms.CheckBox chkEyeDetection;
    private System.Windows.Forms.Label lblMinNeighbors;
    private System.Windows.Forms.NumericUpDown numMinNeighbors;
    private System.Windows.Forms.Label lblFilter;
    private System.Windows.Forms.ComboBox cmbFilter;
    private System.Windows.Forms.Label lblBoxColor;
    private System.Windows.Forms.ComboBox cmbBoxColor;
    private System.Windows.Forms.CheckBox chkShowLabels;
    private System.Windows.Forms.GroupBox grpStats;
    private System.Windows.Forms.Label lblFps;
    private System.Windows.Forms.Label lblFpsVal;
    private System.Windows.Forms.Label lblFacesCount;
    private System.Windows.Forms.Label lblFacesCountVal;
    private System.Windows.Forms.Label lblEyesCount;
    private System.Windows.Forms.Label lblEyesCountVal;
    private System.Windows.Forms.Label lblLatency;
    private System.Windows.Forms.Label lblLatencyVal;
    private System.Windows.Forms.Label lblResolution;
    private System.Windows.Forms.Label lblResolutionVal;
    private System.Windows.Forms.StatusStrip statusStrip;
    private System.Windows.Forms.ToolStripStatusLabel lblStatus;
}
