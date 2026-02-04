namespace Assignment_4._1._2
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
            textInput = new TextBox();
            btnEvaluate = new Button();
            btnPlus = new Button();
            btnMinus = new Button();
            btnMultiply = new Button();
            btnDIvide = new Button();
            btnEight = new Button();
            btnNine = new Button();
            btnSeven = new Button();
            btnTwo = new Button();
            btnThree = new Button();
            btnChangeSign = new Button();
            btnZero = new Button();
            btnPoint = new Button();
            btnOne = new Button();
            btnFive = new Button();
            btnSix = new Button();
            btnFour = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnPercentage = new Button();
            SuspendLayout();
            // 
            // textInput
            // 
            textInput.Location = new Point(12, 12);
            textInput.Multiline = true;
            textInput.Name = "textInput";
            textInput.Size = new Size(294, 56);
            textInput.TabIndex = 0;
            // 
            // btnEvaluate
            // 
            btnEvaluate.BackColor = Color.Gold;
            btnEvaluate.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEvaluate.Location = new Point(238, 370);
            btnEvaluate.Name = "btnEvaluate";
            btnEvaluate.Size = new Size(69, 68);
            btnEvaluate.TabIndex = 10;
            btnEvaluate.Text = "=";
            btnEvaluate.UseVisualStyleBackColor = false;
            btnEvaluate.Click += btnEvaluate_Click;
            // 
            // btnPlus
            // 
            btnPlus.BackColor = Color.Gold;
            btnPlus.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPlus.Location = new Point(237, 296);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(69, 68);
            btnPlus.TabIndex = 11;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = false;
            btnPlus.Click += Op_Click;
            // 
            // btnMinus
            // 
            btnMinus.BackColor = Color.Gold;
            btnMinus.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMinus.Location = new Point(238, 222);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(69, 68);
            btnMinus.TabIndex = 12;
            btnMinus.Text = "-";
            btnMinus.UseVisualStyleBackColor = false;
            btnMinus.Click += Op_Click;
            // 
            // btnMultiply
            // 
            btnMultiply.BackColor = Color.Gold;
            btnMultiply.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMultiply.Location = new Point(237, 148);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(69, 68);
            btnMultiply.TabIndex = 13;
            btnMultiply.Text = "*";
            btnMultiply.UseVisualStyleBackColor = false;
            btnMultiply.Click += Op_Click;
            // 
            // btnDIvide
            // 
            btnDIvide.BackColor = Color.Gold;
            btnDIvide.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDIvide.Location = new Point(238, 74);
            btnDIvide.Name = "btnDIvide";
            btnDIvide.Size = new Size(69, 68);
            btnDIvide.TabIndex = 14;
            btnDIvide.Text = "/";
            btnDIvide.UseVisualStyleBackColor = false;
            btnDIvide.Click += Op_Click;
            // 
            // btnEight
            // 
            btnEight.BackColor = Color.Gold;
            btnEight.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEight.Location = new Point(87, 148);
            btnEight.Name = "btnEight";
            btnEight.Size = new Size(69, 68);
            btnEight.TabIndex = 15;
            btnEight.Text = "8";
            btnEight.UseVisualStyleBackColor = false;
            btnEight.Click += Digit_Click;
            // 
            // btnNine
            // 
            btnNine.BackColor = Color.Gold;
            btnNine.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNine.Location = new Point(162, 148);
            btnNine.Name = "btnNine";
            btnNine.Size = new Size(69, 68);
            btnNine.TabIndex = 16;
            btnNine.Text = "9";
            btnNine.UseVisualStyleBackColor = false;
            btnNine.Click += Digit_Click;
            // 
            // btnSeven
            // 
            btnSeven.BackColor = Color.Gold;
            btnSeven.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSeven.Location = new Point(12, 148);
            btnSeven.Name = "btnSeven";
            btnSeven.Size = new Size(69, 68);
            btnSeven.TabIndex = 17;
            btnSeven.Text = "7";
            btnSeven.UseVisualStyleBackColor = false;
            btnSeven.Click += Digit_Click;
            // 
            // btnTwo
            // 
            btnTwo.BackColor = Color.Gold;
            btnTwo.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTwo.Location = new Point(87, 296);
            btnTwo.Name = "btnTwo";
            btnTwo.Size = new Size(69, 68);
            btnTwo.TabIndex = 18;
            btnTwo.Text = "2";
            btnTwo.UseVisualStyleBackColor = false;
            btnTwo.Click += Digit_Click;
            // 
            // btnThree
            // 
            btnThree.BackColor = Color.Gold;
            btnThree.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThree.Location = new Point(162, 296);
            btnThree.Name = "btnThree";
            btnThree.Size = new Size(69, 68);
            btnThree.TabIndex = 19;
            btnThree.Text = "3";
            btnThree.UseVisualStyleBackColor = false;
            btnThree.Click += Digit_Click;
            // 
            // btnChangeSign
            // 
            btnChangeSign.BackColor = Color.Gold;
            btnChangeSign.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnChangeSign.Location = new Point(12, 370);
            btnChangeSign.Name = "btnChangeSign";
            btnChangeSign.Size = new Size(69, 68);
            btnChangeSign.TabIndex = 20;
            btnChangeSign.Text = "+/-";
            btnChangeSign.UseVisualStyleBackColor = false;
            btnChangeSign.Click += btnChangeSign_Click;
            // 
            // btnZero
            // 
            btnZero.BackColor = Color.Gold;
            btnZero.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnZero.Location = new Point(87, 370);
            btnZero.Name = "btnZero";
            btnZero.Size = new Size(69, 68);
            btnZero.TabIndex = 21;
            btnZero.Text = "0";
            btnZero.UseVisualStyleBackColor = false;
            btnZero.Click += Digit_Click;
            // 
            // btnPoint
            // 
            btnPoint.BackColor = Color.Gold;
            btnPoint.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPoint.Location = new Point(162, 370);
            btnPoint.Name = "btnPoint";
            btnPoint.Size = new Size(69, 68);
            btnPoint.TabIndex = 22;
            btnPoint.Text = ".";
            btnPoint.UseVisualStyleBackColor = false;
            btnPoint.Click += btnPoint_Click;
            // 
            // btnOne
            // 
            btnOne.BackColor = Color.Gold;
            btnOne.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOne.Location = new Point(12, 296);
            btnOne.Name = "btnOne";
            btnOne.Size = new Size(69, 68);
            btnOne.TabIndex = 23;
            btnOne.Text = "1";
            btnOne.UseVisualStyleBackColor = false;
            btnOne.Click += Digit_Click;
            // 
            // btnFive
            // 
            btnFive.BackColor = Color.Gold;
            btnFive.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFive.Location = new Point(87, 222);
            btnFive.Name = "btnFive";
            btnFive.Size = new Size(69, 68);
            btnFive.TabIndex = 25;
            btnFive.Text = "5";
            btnFive.UseVisualStyleBackColor = false;
            btnFive.Click += Digit_Click;
            // 
            // btnSix
            // 
            btnSix.BackColor = Color.Gold;
            btnSix.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSix.Location = new Point(162, 222);
            btnSix.Name = "btnSix";
            btnSix.Size = new Size(69, 68);
            btnSix.TabIndex = 26;
            btnSix.Text = "6";
            btnSix.UseVisualStyleBackColor = false;
            btnSix.Click += Digit_Click;
            // 
            // btnFour
            // 
            btnFour.BackColor = Color.Gold;
            btnFour.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFour.Location = new Point(12, 222);
            btnFour.Name = "btnFour";
            btnFour.Size = new Size(69, 68);
            btnFour.TabIndex = 27;
            btnFour.Text = "4";
            btnFour.UseVisualStyleBackColor = false;
            btnFour.Click += Digit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Gold;
            btnDelete.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(12, 74);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(69, 68);
            btnDelete.TabIndex = 28;
            btnDelete.Text = "Del";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Gold;
            btnClear.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(87, 74);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(69, 68);
            btnClear.TabIndex = 29;
            btnClear.Text = "Clr";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnPercentage
            // 
            btnPercentage.BackColor = Color.Gold;
            btnPercentage.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPercentage.Location = new Point(162, 74);
            btnPercentage.Name = "btnPercentage";
            btnPercentage.Size = new Size(69, 68);
            btnPercentage.TabIndex = 30;
            btnPercentage.Text = "%";
            btnPercentage.UseVisualStyleBackColor = false;
            btnPercentage.Click += btnPercentage_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(319, 450);
            Controls.Add(btnPercentage);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnFour);
            Controls.Add(btnSix);
            Controls.Add(btnFive);
            Controls.Add(btnOne);
            Controls.Add(btnPoint);
            Controls.Add(btnZero);
            Controls.Add(btnChangeSign);
            Controls.Add(btnThree);
            Controls.Add(btnTwo);
            Controls.Add(btnSeven);
            Controls.Add(btnNine);
            Controls.Add(btnEight);
            Controls.Add(btnDIvide);
            Controls.Add(btnMultiply);
            Controls.Add(btnMinus);
            Controls.Add(btnPlus);
            Controls.Add(btnEvaluate);
            Controls.Add(textInput);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textInput;
        private Button btnEvaluate;
        private Button btnPlus;
        private Button btnMinus;
        private Button btnMultiply;
        private Button btnDIvide;
        private Button btnEight;
        private Button btnNine;
        private Button btnSeven;
        private Button btnTwo;
        private Button btnThree;
        private Button btnChangeSign;
        private Button btnZero;
        private Button btnPoint;
        private Button btnOne;
        private Button btnFive;
        private Button btnSix;
        private Button btnFour;
        private Button btnDelete;
        private Button btnClear;
        private Button btnPercentage;
    }
}
