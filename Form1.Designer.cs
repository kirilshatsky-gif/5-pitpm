namespace _5
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabLinear = new System.Windows.Forms.TabPage();
            this.lblX = new System.Windows.Forms.Label();
            this.txtX = new System.Windows.Forms.TextBox();
            this.lblY = new System.Windows.Forms.Label();
            this.txtY = new System.Windows.Forms.TextBox();
            this.lblZ = new System.Windows.Forms.Label();
            this.txtZ = new System.Windows.Forms.TextBox();
            this.btnLinear = new System.Windows.Forms.Button();
            this.lblLinearResult = new System.Windows.Forms.Label();
            this.tabBranch = new System.Windows.Forms.TabPage();
            this.lblBX = new System.Windows.Forms.Label();
            this.txtBX = new System.Windows.Forms.TextBox();
            this.lblBY = new System.Windows.Forms.Label();
            this.txtBY = new System.Windows.Forms.TextBox();
            this.btnBranch = new System.Windows.Forms.Button();
            this.lblBranchResult = new System.Windows.Forms.Label();
            this.groupBoxFunc = new System.Windows.Forms.GroupBox();
            this.radioCos = new System.Windows.Forms.RadioButton();
            this.radioSquare = new System.Windows.Forms.RadioButton();
            this.radioExp = new System.Windows.Forms.RadioButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.tabControl1.SuspendLayout();
            this.tabLinear.SuspendLayout();
            this.tabBranch.SuspendLayout();
            this.groupBoxFunc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabLinear);
            this.tabControl1.Controls.Add(this.tabBranch);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(423, 329);
            this.tabControl1.TabIndex = 0;
            // 
            // tabLinear
            // 
            this.tabLinear.Controls.Add(this.pictureBox1);
            this.tabLinear.Controls.Add(this.lblX);
            this.tabLinear.Controls.Add(this.txtX);
            this.tabLinear.Controls.Add(this.lblY);
            this.tabLinear.Controls.Add(this.txtY);
            this.tabLinear.Controls.Add(this.lblZ);
            this.tabLinear.Controls.Add(this.txtZ);
            this.tabLinear.Controls.Add(this.btnLinear);
            this.tabLinear.Controls.Add(this.lblLinearResult);
            this.tabLinear.Location = new System.Drawing.Point(4, 22);
            this.tabLinear.Name = "tabLinear";
            this.tabLinear.Padding = new System.Windows.Forms.Padding(3);
            this.tabLinear.Size = new System.Drawing.Size(415, 303);
            this.tabLinear.TabIndex = 0;
            this.tabLinear.Text = "Линейный алгоритм";
            this.tabLinear.UseVisualStyleBackColor = true;
            // 
            // lblX
            // 
            this.lblX.AutoSize = true;
            this.lblX.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblX.Location = new System.Drawing.Point(30, 121);
            this.lblX.Name = "lblX";
            this.lblX.Size = new System.Drawing.Size(26, 17);
            this.lblX.TabIndex = 0;
            this.lblX.Text = "x =";
            // 
            // txtX
            // 
            this.txtX.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtX.Location = new System.Drawing.Point(64, 119);
            this.txtX.Name = "txtX";
            this.txtX.Size = new System.Drawing.Size(86, 23);
            this.txtX.TabIndex = 1;
            // 
            // lblY
            // 
            this.lblY.AutoSize = true;
            this.lblY.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblY.Location = new System.Drawing.Point(30, 156);
            this.lblY.Name = "lblY";
            this.lblY.Size = new System.Drawing.Size(27, 17);
            this.lblY.TabIndex = 2;
            this.lblY.Text = "y =";
            // 
            // txtY
            // 
            this.txtY.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtY.Location = new System.Drawing.Point(64, 153);
            this.txtY.Name = "txtY";
            this.txtY.Size = new System.Drawing.Size(86, 23);
            this.txtY.TabIndex = 2;
            // 
            // lblZ
            // 
            this.lblZ.AutoSize = true;
            this.lblZ.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblZ.Location = new System.Drawing.Point(30, 191);
            this.lblZ.Name = "lblZ";
            this.lblZ.Size = new System.Drawing.Size(27, 17);
            this.lblZ.TabIndex = 3;
            this.lblZ.Text = "z =";
            // 
            // txtZ
            // 
            this.txtZ.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtZ.Location = new System.Drawing.Point(64, 188);
            this.txtZ.Name = "txtZ";
            this.txtZ.Size = new System.Drawing.Size(86, 23);
            this.txtZ.TabIndex = 3;
            // 
            // btnLinear
            // 
            this.btnLinear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnLinear.Location = new System.Drawing.Point(175, 119);
            this.btnLinear.Name = "btnLinear";
            this.btnLinear.Size = new System.Drawing.Size(86, 26);
            this.btnLinear.TabIndex = 4;
            this.btnLinear.Text = "Вычислить";
            this.btnLinear.UseVisualStyleBackColor = true;
            this.btnLinear.Click += new System.EventHandler(this.btnLinear_Click);
            // 
            // lblLinearResult
            // 
            this.lblLinearResult.AutoSize = true;
            this.lblLinearResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblLinearResult.Location = new System.Drawing.Point(30, 238);
            this.lblLinearResult.Name = "lblLinearResult";
            this.lblLinearResult.Size = new System.Drawing.Size(80, 17);
            this.lblLinearResult.TabIndex = 4;
            this.lblLinearResult.Text = "Результат:";
            // 
            // tabBranch
            // 
            this.tabBranch.Controls.Add(this.pictureBox2);
            this.tabBranch.Controls.Add(this.lblBX);
            this.tabBranch.Controls.Add(this.txtBX);
            this.tabBranch.Controls.Add(this.lblBY);
            this.tabBranch.Controls.Add(this.txtBY);
            this.tabBranch.Controls.Add(this.btnBranch);
            this.tabBranch.Controls.Add(this.lblBranchResult);
            this.tabBranch.Controls.Add(this.groupBoxFunc);
            this.tabBranch.Location = new System.Drawing.Point(4, 22);
            this.tabBranch.Name = "tabBranch";
            this.tabBranch.Padding = new System.Windows.Forms.Padding(3);
            this.tabBranch.Size = new System.Drawing.Size(415, 303);
            this.tabBranch.TabIndex = 1;
            this.tabBranch.Text = "Разветвляющийся алгоритм";
            this.tabBranch.UseVisualStyleBackColor = true;
            // 
            // lblBX
            // 
            this.lblBX.AutoSize = true;
            this.lblBX.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblBX.Location = new System.Drawing.Point(29, 97);
            this.lblBX.Name = "lblBX";
            this.lblBX.Size = new System.Drawing.Size(26, 17);
            this.lblBX.TabIndex = 0;
            this.lblBX.Text = "x =";
            // 
            // txtBX
            // 
            this.txtBX.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtBX.Location = new System.Drawing.Point(63, 95);
            this.txtBX.Name = "txtBX";
            this.txtBX.Size = new System.Drawing.Size(86, 23);
            this.txtBX.TabIndex = 1;
            // 
            // lblBY
            // 
            this.lblBY.AutoSize = true;
            this.lblBY.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblBY.Location = new System.Drawing.Point(29, 132);
            this.lblBY.Name = "lblBY";
            this.lblBY.Size = new System.Drawing.Size(27, 17);
            this.lblBY.TabIndex = 2;
            this.lblBY.Text = "y =";
            // 
            // txtBY
            // 
            this.txtBY.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtBY.Location = new System.Drawing.Point(63, 129);
            this.txtBY.Name = "txtBY";
            this.txtBY.Size = new System.Drawing.Size(86, 23);
            this.txtBY.TabIndex = 3;
            // 
            // btnBranch
            // 
            this.btnBranch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnBranch.Location = new System.Drawing.Point(174, 95);
            this.btnBranch.Name = "btnBranch";
            this.btnBranch.Size = new System.Drawing.Size(86, 26);
            this.btnBranch.TabIndex = 4;
            this.btnBranch.Text = "Вычислить";
            this.btnBranch.UseVisualStyleBackColor = true;
            this.btnBranch.Click += new System.EventHandler(this.btnBranch_Click);
            // 
            // lblBranchResult
            // 
            this.lblBranchResult.AutoSize = true;
            this.lblBranchResult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblBranchResult.Location = new System.Drawing.Point(29, 240);
            this.lblBranchResult.Name = "lblBranchResult";
            this.lblBranchResult.Size = new System.Drawing.Size(80, 17);
            this.lblBranchResult.TabIndex = 5;
            this.lblBranchResult.Text = "Результат:";
            // 
            // groupBoxFunc
            // 
            this.groupBoxFunc.Controls.Add(this.radioCos);
            this.groupBoxFunc.Controls.Add(this.radioSquare);
            this.groupBoxFunc.Controls.Add(this.radioExp);
            this.groupBoxFunc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.groupBoxFunc.Location = new System.Drawing.Point(29, 171);
            this.groupBoxFunc.Name = "groupBoxFunc";
            this.groupBoxFunc.Size = new System.Drawing.Size(231, 52);
            this.groupBoxFunc.TabIndex = 5;
            this.groupBoxFunc.TabStop = false;
            this.groupBoxFunc.Text = "Выберите f(x)";
            // 
            // radioCos
            // 
            this.radioCos.AutoSize = true;
            this.radioCos.Checked = true;
            this.radioCos.Location = new System.Drawing.Point(9, 23);
            this.radioCos.Name = "radioCos";
            this.radioCos.Size = new System.Drawing.Size(58, 19);
            this.radioCos.TabIndex = 0;
            this.radioCos.TabStop = true;
            this.radioCos.Text = "cos(x)";
            // 
            // radioSquare
            // 
            this.radioSquare.AutoSize = true;
            this.radioSquare.Location = new System.Drawing.Point(77, 23);
            this.radioSquare.Name = "radioSquare";
            this.radioSquare.Size = new System.Drawing.Size(35, 19);
            this.radioSquare.TabIndex = 1;
            this.radioSquare.Text = "x²";
            // 
            // radioExp
            // 
            this.radioExp.AutoSize = true;
            this.radioExp.Location = new System.Drawing.Point(146, 23);
            this.radioExp.Name = "radioExp";
            this.radioExp.Size = new System.Drawing.Size(44, 19);
            this.radioExp.TabIndex = 2;
            this.radioExp.Text = "e^x";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(33, 22);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(364, 80);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(29, 6);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(248, 83);
            this.pictureBox2.TabIndex = 6;
            this.pictureBox2.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(423, 329);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Лабораторная работа №5 – Ручная отладка";
            this.tabControl1.ResumeLayout(false);
            this.tabLinear.ResumeLayout(false);
            this.tabLinear.PerformLayout();
            this.tabBranch.ResumeLayout(false);
            this.tabBranch.PerformLayout();
            this.groupBoxFunc.ResumeLayout(false);
            this.groupBoxFunc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabLinear;
        private System.Windows.Forms.TabPage tabBranch;
        private System.Windows.Forms.Label lblX, lblY, lblZ;
        private System.Windows.Forms.TextBox txtX, txtY, txtZ;
        private System.Windows.Forms.Button btnLinear;
        private System.Windows.Forms.Label lblLinearResult;
        private System.Windows.Forms.Label lblBX, lblBY;
        private System.Windows.Forms.TextBox txtBX, txtBY;
        private System.Windows.Forms.Button btnBranch;
        private System.Windows.Forms.Label lblBranchResult;
        private System.Windows.Forms.GroupBox groupBoxFunc;
        private System.Windows.Forms.RadioButton radioCos, radioSquare, radioExp;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}