namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            TreeNode treeNode1 = new TreeNode("Седан");
            TreeNode treeNode2 = new TreeNode("Легковые", new TreeNode[] { treeNode1 });
            TreeNode treeNode3 = new TreeNode("Газель");
            TreeNode treeNode4 = new TreeNode("Грузовые", new TreeNode[] { treeNode3 });
            TreeNode treeNode5 = new TreeNode("Автомобиль", new TreeNode[] { treeNode2, treeNode4 });
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            linkLabel1 = new LinkLabel();
            textBox1 = new TextBox();
            treeView1 = new TreeView();
            imageList1 = new ImageList(components);
            SuspendLayout();
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI Black", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Cyan;
            button1.Location = new Point(94, 24);
            button1.Name = "button1";
            button1.Size = new Size(119, 65);
            button1.TabIndex = 0;
            button1.Text = "&Kalimos";
            button1.TextImageRelation = TextImageRelation.ImageBeforeText;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.ForeColor = SystemColors.Desktop;
            button2.Location = new Point(138, 281);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 1;
            button2.Text = "ОК";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.ForeColor = SystemColors.ControlText;
            button3.Location = new Point(503, 281);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 2;
            button3.Text = "НЕ";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // linkLabel1
            // 
            linkLabel1.ActiveLinkColor = Color.Lime;
            linkLabel1.AutoSize = true;
            linkLabel1.LinkBehavior = LinkBehavior.HoverUnderline;
            linkLabel1.LinkColor = Color.Black;
            linkLabel1.Location = new Point(500, 107);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(60, 15);
            linkLabel1.TabIndex = 3;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "linkLabel1";
            linkLabel1.VisitedLinkColor = Color.Red;
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(284, 215);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ScrollBars = ScrollBars.Vertical;
            textBox1.Size = new Size(160, 184);
            textBox1.TabIndex = 4;
            // 
            // treeView1
            // 
            treeView1.CheckBoxes = true;
            treeView1.ImageIndex = 1;
            treeView1.ImageList = imageList1;
            treeView1.Location = new Point(632, 115);
            treeView1.Name = "treeView1";
            treeNode1.ImageKey = "ТОП дз (2).png";
            treeNode1.Name = "Узел3";
            treeNode1.Text = "Седан";
            treeNode2.ImageIndex = 2;
            treeNode2.Name = "Узел1";
            treeNode2.Text = "Легковые";
            treeNode3.ImageKey = "AssetPack_V01_FREE.png";
            treeNode3.Name = "Узел4";
            treeNode3.Text = "Газель";
            treeNode4.ImageKey = "ТОП дз (1).png";
            treeNode4.Name = "Узел2";
            treeNode4.Text = "Грузовые";
            treeNode5.ImageIndex = 2;
            treeNode5.Name = "Узел0";
            treeNode5.Text = "Автомобиль";
            treeView1.Nodes.AddRange(new TreeNode[] { treeNode5 });
            treeView1.SelectedImageIndex = 0;
            treeView1.Size = new Size(156, 250);
            treeView1.TabIndex = 5;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "ТОП дз (2).png");
            imageList1.Images.SetKeyName(1, "AssetPack_V01_FREE.png");
            imageList1.Images.SetKeyName(2, "ТОП дз (1).png");
            // 
            // Form1
            // 
            AcceptButton = button2;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            CancelButton = button3;
            ClientSize = new Size(800, 450);
            Controls.Add(treeView1);
            Controls.Add(textBox1);
            Controls.Add(linkLabel1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            ForeColor = SystemColors.Highlight;
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private LinkLabel linkLabel1;
        private TextBox textBox1;
        private TreeView treeView1;
        private ImageList imageList1;
    }
}
