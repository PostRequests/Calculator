namespace Calculator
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            tBox = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            button24 = new Button();
            point = new Button();
            num0 = new Button();
            button21 = new Button();
            button20 = new Button();
            num3 = new Button();
            num2 = new Button();
            num1 = new Button();
            button16 = new Button();
            num6 = new Button();
            num5 = new Button();
            num4 = new Button();
            button12 = new Button();
            num9 = new Button();
            num8 = new Button();
            num7 = new Button();
            button8 = new Button();
            button7 = new Button();
            button6 = new Button();
            button5 = new Button();
            backSpace = new Button();
            buttonC = new Button();
            buttonCE = new Button();
            percent = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.ForeColor = SystemColors.ActiveBorder;
            label1.ImageAlign = ContentAlignment.TopCenter;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(315, 42);
            label1.TabIndex = 0;
            label1.TextAlign = ContentAlignment.BottomRight;
            // 
            // tBox
            // 
            tBox.BackColor = Color.FromArgb(32, 32, 32);
            tBox.BorderStyle = BorderStyle.FixedSingle;
            tBox.Dock = DockStyle.Top;
            tBox.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 204);
            tBox.ForeColor = SystemColors.Window;
            tBox.Location = new Point(0, 42);
            tBox.Name = "tBox";
            tBox.ReadOnly = true;
            tBox.Size = new Size(315, 71);
            tBox.TabIndex = 1;
            tBox.Text = "0";
            tBox.TextAlign = HorizontalAlignment.Right;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(button24, 3, 5);
            tableLayoutPanel1.Controls.Add(point, 2, 5);
            tableLayoutPanel1.Controls.Add(num0, 1, 5);
            tableLayoutPanel1.Controls.Add(button21, 0, 5);
            tableLayoutPanel1.Controls.Add(button20, 3, 4);
            tableLayoutPanel1.Controls.Add(num3, 2, 4);
            tableLayoutPanel1.Controls.Add(num2, 1, 4);
            tableLayoutPanel1.Controls.Add(num1, 0, 4);
            tableLayoutPanel1.Controls.Add(button16, 3, 3);
            tableLayoutPanel1.Controls.Add(num6, 2, 3);
            tableLayoutPanel1.Controls.Add(num5, 1, 3);
            tableLayoutPanel1.Controls.Add(num4, 0, 3);
            tableLayoutPanel1.Controls.Add(button12, 3, 2);
            tableLayoutPanel1.Controls.Add(num9, 2, 2);
            tableLayoutPanel1.Controls.Add(num8, 1, 2);
            tableLayoutPanel1.Controls.Add(num7, 0, 2);
            tableLayoutPanel1.Controls.Add(button8, 3, 1);
            tableLayoutPanel1.Controls.Add(button7, 2, 1);
            tableLayoutPanel1.Controls.Add(button6, 1, 1);
            tableLayoutPanel1.Controls.Add(button5, 0, 1);
            tableLayoutPanel1.Controls.Add(backSpace, 3, 0);
            tableLayoutPanel1.Controls.Add(buttonC, 2, 0);
            tableLayoutPanel1.Controls.Add(buttonCE, 1, 0);
            tableLayoutPanel1.Controls.Add(percent, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Font = new Font("Arial Narrow", 15.75F);
            tableLayoutPanel1.Location = new Point(0, 113);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel1.Size = new Size(315, 322);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // button24
            // 
            button24.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button24.BackColor = Color.FromArgb(118, 185, 237);
            button24.Dock = DockStyle.Fill;
            button24.FlatAppearance.BorderSize = 0;
            button24.FlatStyle = FlatStyle.Flat;
            button24.Font = new Font("Arial Narrow", 15.75F);
            button24.ForeColor = SystemColors.ActiveCaptionText;
            button24.Location = new Point(236, 267);
            button24.Margin = new Padding(2);
            button24.Name = "button24";
            button24.Size = new Size(77, 53);
            button24.TabIndex = 23;
            button24.Text = "=";
            button24.UseVisualStyleBackColor = false;
            button24.Click += button24_Click;
            // 
            // point
            // 
            point.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            point.BackColor = Color.FromArgb(59, 59, 59);
            point.Dock = DockStyle.Fill;
            point.FlatAppearance.BorderSize = 0;
            point.FlatStyle = FlatStyle.Flat;
            point.Font = new Font("Arial Narrow", 15.75F);
            point.Location = new Point(159, 268);
            point.Name = "point";
            point.Size = new Size(72, 51);
            point.TabIndex = 22;
            point.Text = ",";
            point.UseVisualStyleBackColor = false;
            point.Click += num_Click;
            // 
            // num0
            // 
            num0.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            num0.BackColor = Color.FromArgb(59, 59, 59);
            num0.Dock = DockStyle.Fill;
            num0.FlatAppearance.BorderSize = 0;
            num0.FlatStyle = FlatStyle.Flat;
            num0.Font = new Font("Arial Narrow", 15.75F);
            num0.Location = new Point(81, 268);
            num0.Name = "num0";
            num0.Size = new Size(72, 51);
            num0.TabIndex = 21;
            num0.Text = "0";
            num0.UseVisualStyleBackColor = false;
            num0.Click += num_Click;
            // 
            // button21
            // 
            button21.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button21.BackColor = Color.FromArgb(59, 59, 59);
            button21.Dock = DockStyle.Fill;
            button21.FlatAppearance.BorderSize = 0;
            button21.FlatStyle = FlatStyle.Flat;
            button21.Font = new Font("Arial Narrow", 15.75F);
            button21.Location = new Point(3, 268);
            button21.Name = "button21";
            button21.Size = new Size(72, 51);
            button21.TabIndex = 20;
            button21.Text = "+/-";
            button21.UseVisualStyleBackColor = false;
            button21.Click += button21_Click;
            // 
            // button20
            // 
            button20.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button20.BackColor = Color.FromArgb(50, 50, 50);
            button20.Dock = DockStyle.Fill;
            button20.FlatAppearance.BorderSize = 0;
            button20.FlatStyle = FlatStyle.Flat;
            button20.Font = new Font("Arial Narrow", 15.75F);
            button20.Location = new Point(237, 215);
            button20.Name = "button20";
            button20.Size = new Size(75, 47);
            button20.TabIndex = 19;
            button20.Text = "+";
            button20.UseVisualStyleBackColor = false;
            button20.Click += button8_Click;
            // 
            // num3
            // 
            num3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            num3.BackColor = Color.FromArgb(59, 59, 59);
            num3.Dock = DockStyle.Fill;
            num3.FlatAppearance.BorderSize = 0;
            num3.FlatStyle = FlatStyle.Flat;
            num3.Font = new Font("Arial Narrow", 15.75F);
            num3.Location = new Point(159, 215);
            num3.Name = "num3";
            num3.Size = new Size(72, 47);
            num3.TabIndex = 18;
            num3.Text = "3";
            num3.UseVisualStyleBackColor = false;
            num3.Click += num_Click;
            // 
            // num2
            // 
            num2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            num2.BackColor = Color.FromArgb(59, 59, 59);
            num2.Dock = DockStyle.Fill;
            num2.FlatAppearance.BorderSize = 0;
            num2.FlatStyle = FlatStyle.Flat;
            num2.Font = new Font("Arial Narrow", 15.75F);
            num2.Location = new Point(81, 215);
            num2.Name = "num2";
            num2.Size = new Size(72, 47);
            num2.TabIndex = 17;
            num2.Text = "2";
            num2.UseVisualStyleBackColor = false;
            num2.Click += num_Click;
            // 
            // num1
            // 
            num1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            num1.BackColor = Color.FromArgb(59, 59, 59);
            num1.Dock = DockStyle.Fill;
            num1.FlatAppearance.BorderSize = 0;
            num1.FlatStyle = FlatStyle.Flat;
            num1.Font = new Font("Arial Narrow", 15.75F);
            num1.Location = new Point(3, 215);
            num1.Name = "num1";
            num1.Size = new Size(72, 47);
            num1.TabIndex = 16;
            num1.Text = "1";
            num1.UseVisualStyleBackColor = false;
            num1.Click += num_Click;
            // 
            // button16
            // 
            button16.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button16.BackColor = Color.FromArgb(50, 50, 50);
            button16.Dock = DockStyle.Fill;
            button16.FlatAppearance.BorderSize = 0;
            button16.FlatStyle = FlatStyle.Flat;
            button16.Font = new Font("Arial Narrow", 15.75F);
            button16.Location = new Point(237, 162);
            button16.Name = "button16";
            button16.Size = new Size(75, 47);
            button16.TabIndex = 15;
            button16.Text = "-";
            button16.UseVisualStyleBackColor = false;
            button16.Click += button8_Click;
            // 
            // num6
            // 
            num6.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            num6.BackColor = Color.FromArgb(59, 59, 59);
            num6.Dock = DockStyle.Fill;
            num6.FlatAppearance.BorderSize = 0;
            num6.FlatStyle = FlatStyle.Flat;
            num6.Font = new Font("Arial Narrow", 15.75F);
            num6.Location = new Point(159, 162);
            num6.Name = "num6";
            num6.Size = new Size(72, 47);
            num6.TabIndex = 14;
            num6.Text = "6";
            num6.UseVisualStyleBackColor = false;
            num6.Click += num_Click;
            // 
            // num5
            // 
            num5.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            num5.BackColor = Color.FromArgb(59, 59, 59);
            num5.Dock = DockStyle.Fill;
            num5.FlatAppearance.BorderSize = 0;
            num5.FlatStyle = FlatStyle.Flat;
            num5.Font = new Font("Arial Narrow", 15.75F);
            num5.Location = new Point(81, 162);
            num5.Name = "num5";
            num5.Size = new Size(72, 47);
            num5.TabIndex = 13;
            num5.Text = "5";
            num5.UseVisualStyleBackColor = false;
            num5.Click += num_Click;
            // 
            // num4
            // 
            num4.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            num4.BackColor = Color.FromArgb(59, 59, 59);
            num4.Dock = DockStyle.Fill;
            num4.FlatAppearance.BorderSize = 0;
            num4.FlatStyle = FlatStyle.Flat;
            num4.Font = new Font("Arial Narrow", 15.75F);
            num4.Location = new Point(3, 162);
            num4.Name = "num4";
            num4.Size = new Size(72, 47);
            num4.TabIndex = 12;
            num4.Text = "4";
            num4.UseVisualStyleBackColor = false;
            num4.Click += num_Click;
            // 
            // button12
            // 
            button12.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button12.BackColor = Color.FromArgb(50, 50, 50);
            button12.Dock = DockStyle.Fill;
            button12.FlatAppearance.BorderSize = 0;
            button12.FlatStyle = FlatStyle.Flat;
            button12.Font = new Font("Arial Narrow", 15.75F);
            button12.Location = new Point(237, 109);
            button12.Name = "button12";
            button12.Size = new Size(75, 47);
            button12.TabIndex = 11;
            button12.Text = "x";
            button12.UseVisualStyleBackColor = false;
            button12.Click += button8_Click;
            // 
            // num9
            // 
            num9.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            num9.BackColor = Color.FromArgb(59, 59, 59);
            num9.Dock = DockStyle.Fill;
            num9.FlatAppearance.BorderSize = 0;
            num9.FlatStyle = FlatStyle.Flat;
            num9.Font = new Font("Arial Narrow", 15.75F);
            num9.Location = new Point(159, 109);
            num9.Name = "num9";
            num9.Size = new Size(72, 47);
            num9.TabIndex = 10;
            num9.Text = "9";
            num9.UseVisualStyleBackColor = false;
            num9.Click += num_Click;
            // 
            // num8
            // 
            num8.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            num8.BackColor = Color.FromArgb(59, 59, 59);
            num8.Dock = DockStyle.Fill;
            num8.FlatAppearance.BorderSize = 0;
            num8.FlatStyle = FlatStyle.Flat;
            num8.Font = new Font("Arial Narrow", 15.75F);
            num8.Location = new Point(81, 109);
            num8.Name = "num8";
            num8.Size = new Size(72, 47);
            num8.TabIndex = 9;
            num8.Text = "8";
            num8.UseVisualStyleBackColor = false;
            num8.Click += num_Click;
            // 
            // num7
            // 
            num7.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            num7.BackColor = Color.FromArgb(59, 59, 59);
            num7.Dock = DockStyle.Fill;
            num7.FlatAppearance.BorderSize = 0;
            num7.FlatStyle = FlatStyle.Flat;
            num7.Font = new Font("Arial Narrow", 15.75F);
            num7.Location = new Point(3, 109);
            num7.Name = "num7";
            num7.Size = new Size(72, 47);
            num7.TabIndex = 8;
            num7.Text = "7";
            num7.UseVisualStyleBackColor = false;
            num7.Click += num_Click;
            // 
            // button8
            // 
            button8.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button8.BackColor = Color.FromArgb(50, 50, 50);
            button8.Dock = DockStyle.Fill;
            button8.FlatAppearance.BorderSize = 0;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Arial Narrow", 15.75F);
            button8.Location = new Point(237, 56);
            button8.Name = "button8";
            button8.Size = new Size(75, 47);
            button8.TabIndex = 7;
            button8.Text = "÷";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // button7
            // 
            button7.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button7.BackColor = Color.FromArgb(50, 50, 50);
            button7.Dock = DockStyle.Fill;
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Arial Narrow", 15.75F);
            button7.Location = new Point(159, 56);
            button7.Name = "button7";
            button7.Size = new Size(72, 47);
            button7.TabIndex = 6;
            button7.Text = "²√x";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button6
            // 
            button6.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button6.BackColor = Color.FromArgb(50, 50, 50);
            button6.Dock = DockStyle.Fill;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Arial Narrow", 15.75F);
            button6.Location = new Point(81, 56);
            button6.Name = "button6";
            button6.Size = new Size(72, 47);
            button6.TabIndex = 5;
            button6.Text = "x²";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button5.BackColor = Color.FromArgb(50, 50, 50);
            button5.Dock = DockStyle.Fill;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Arial Narrow", 15.75F);
            button5.Location = new Point(3, 56);
            button5.Name = "button5";
            button5.Size = new Size(72, 47);
            button5.TabIndex = 4;
            button5.Text = "1/x";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // backSpace
            // 
            backSpace.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            backSpace.BackColor = Color.FromArgb(50, 50, 50);
            backSpace.Dock = DockStyle.Fill;
            backSpace.FlatAppearance.BorderSize = 0;
            backSpace.FlatStyle = FlatStyle.Flat;
            backSpace.Font = new Font("Arial Narrow", 15.75F);
            backSpace.Location = new Point(237, 3);
            backSpace.Name = "backSpace";
            backSpace.Size = new Size(75, 47);
            backSpace.TabIndex = 3;
            backSpace.Text = "⌫";
            backSpace.UseVisualStyleBackColor = false;
            backSpace.Click += backSpace_Click;
            // 
            // buttonC
            // 
            buttonC.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            buttonC.BackColor = Color.FromArgb(50, 50, 50);
            buttonC.Dock = DockStyle.Fill;
            buttonC.FlatAppearance.BorderSize = 0;
            buttonC.FlatStyle = FlatStyle.Flat;
            buttonC.Font = new Font("Arial Narrow", 15.75F);
            buttonC.Location = new Point(159, 3);
            buttonC.Name = "buttonC";
            buttonC.Size = new Size(72, 47);
            buttonC.TabIndex = 2;
            buttonC.Text = "C";
            buttonC.UseVisualStyleBackColor = false;
            buttonC.Click += buttonC_Click;
            // 
            // buttonCE
            // 
            buttonCE.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            buttonCE.BackColor = Color.FromArgb(50, 50, 50);
            buttonCE.Dock = DockStyle.Fill;
            buttonCE.FlatAppearance.BorderSize = 0;
            buttonCE.FlatStyle = FlatStyle.Flat;
            buttonCE.Font = new Font("Arial Narrow", 15.75F);
            buttonCE.Location = new Point(81, 3);
            buttonCE.Name = "buttonCE";
            buttonCE.Size = new Size(72, 47);
            buttonCE.TabIndex = 1;
            buttonCE.Text = "CE";
            buttonCE.UseVisualStyleBackColor = false;
            buttonCE.Click += buttonCE_Click;
            // 
            // percent
            // 
            percent.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            percent.BackColor = Color.FromArgb(50, 50, 50);
            percent.Dock = DockStyle.Fill;
            percent.FlatAppearance.BorderSize = 0;
            percent.FlatStyle = FlatStyle.Flat;
            percent.Font = new Font("Arial Narrow", 15.75F);
            percent.Location = new Point(3, 3);
            percent.Name = "percent";
            percent.Size = new Size(72, 47);
            percent.TabIndex = 0;
            percent.Text = "%";
            percent.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(315, 435);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(tBox);
            Controls.Add(label1);
            ForeColor = SystemColors.Control;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Калькулятор";
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox tBox;
        private TableLayoutPanel tableLayoutPanel1;
        private Button percent;
        private Button button24;
        private Button point;
        private Button num0;
        private Button button21;
        private Button button20;
        private Button num3;
        private Button num2;
        private Button num1;
        private Button button16;
        private Button num6;
        private Button num5;
        private Button num4;
        private Button button12;
        private Button num9;
        private Button num8;
        private Button num7;
        private Button button8;
        private Button button7;
        private Button button6;
        private Button button5;
        private Button backSpace;
        private Button buttonC;
        private Button buttonCE;
    }
}
