namespace calculatorApp
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.input1Label = new System.Windows.Forms.Label();
            this.operatorSign = new System.Windows.Forms.Label();
            this.operatorLabel = new System.Windows.Forms.Label();
            this.input2Label = new System.Windows.Forms.Label();
            this.equalLabel = new System.Windows.Forms.Label();
            this.result = new System.Windows.Forms.Label();
            this.resultLabel = new System.Windows.Forms.Label();
            this.addBtn = new System.Windows.Forms.Button();
            this.subtractBtn = new System.Windows.Forms.Button();
            this.multiplyBtn = new System.Windows.Forms.Button();
            this.divideBtn = new System.Windows.Forms.Button();
            this.inputBox1 = new System.Windows.Forms.TextBox();
            this.inputBox2 = new System.Windows.Forms.TextBox();
            this.powerBtn = new System.Windows.Forms.Button();
            this.sqrRtBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // input1Label
            // 
            this.input1Label.AutoSize = true;
            this.input1Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.input1Label.Location = new System.Drawing.Point(92, 62);
            this.input1Label.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.input1Label.Name = "input1Label";
            this.input1Label.Size = new System.Drawing.Size(51, 18);
            this.input1Label.TabIndex = 0;
            this.input1Label.Text = "Input 1";
            // 
            // operatorSign
            // 
            this.operatorSign.AutoSize = true;
            this.operatorSign.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.operatorSign.Location = new System.Drawing.Point(201, 91);
            this.operatorSign.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.operatorSign.Name = "operatorSign";
            this.operatorSign.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.operatorSign.Size = new System.Drawing.Size(20, 18);
            this.operatorSign.TabIndex = 2;
            this.operatorSign.Text = "...";
            // 
            // operatorLabel
            // 
            this.operatorLabel.AutoSize = true;
            this.operatorLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.operatorLabel.Location = new System.Drawing.Point(178, 62);
            this.operatorLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.operatorLabel.Name = "operatorLabel";
            this.operatorLabel.Size = new System.Drawing.Size(67, 18);
            this.operatorLabel.TabIndex = 3;
            this.operatorLabel.Text = "Operator";
            // 
            // input2Label
            // 
            this.input2Label.AutoSize = true;
            this.input2Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.input2Label.Location = new System.Drawing.Point(273, 62);
            this.input2Label.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.input2Label.Name = "input2Label";
            this.input2Label.Size = new System.Drawing.Size(51, 18);
            this.input2Label.TabIndex = 4;
            this.input2Label.Text = "Input 2";
            // 
            // equalLabel
            // 
            this.equalLabel.AutoSize = true;
            this.equalLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.equalLabel.Location = new System.Drawing.Point(351, 91);
            this.equalLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.equalLabel.Name = "equalLabel";
            this.equalLabel.Size = new System.Drawing.Size(17, 18);
            this.equalLabel.TabIndex = 6;
            this.equalLabel.Text = "=";
            // 
            // result
            // 
            this.result.AutoSize = true;
            this.result.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.result.Location = new System.Drawing.Point(397, 91);
            this.result.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.result.Name = "result";
            this.result.Size = new System.Drawing.Size(20, 18);
            this.result.TabIndex = 7;
            this.result.Text = "...";
            // 
            // resultLabel
            // 
            this.resultLabel.AutoSize = true;
            this.resultLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.resultLabel.Location = new System.Drawing.Point(383, 62);
            this.resultLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.resultLabel.Name = "resultLabel";
            this.resultLabel.Size = new System.Drawing.Size(50, 18);
            this.resultLabel.TabIndex = 8;
            this.resultLabel.Text = "Result";
            // 
            // addBtn
            // 
            this.addBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addBtn.Location = new System.Drawing.Point(51, 142);
            this.addBtn.Margin = new System.Windows.Forms.Padding(4);
            this.addBtn.Name = "addBtn";
            this.addBtn.Size = new System.Drawing.Size(100, 39);
            this.addBtn.TabIndex = 9;
            this.addBtn.Text = "Add";
            this.addBtn.UseVisualStyleBackColor = true;
            this.addBtn.Click += new System.EventHandler(this.addBtn_Click);
            // 
            // subtractBtn
            // 
            this.subtractBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subtractBtn.Location = new System.Drawing.Point(159, 142);
            this.subtractBtn.Margin = new System.Windows.Forms.Padding(4);
            this.subtractBtn.Name = "subtractBtn";
            this.subtractBtn.Size = new System.Drawing.Size(100, 39);
            this.subtractBtn.TabIndex = 10;
            this.subtractBtn.Text = "Subtract";
            this.subtractBtn.UseVisualStyleBackColor = true;
            this.subtractBtn.Click += new System.EventHandler(this.subtractBtn_Click);
            // 
            // multiplyBtn
            // 
            this.multiplyBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.multiplyBtn.Location = new System.Drawing.Point(267, 142);
            this.multiplyBtn.Margin = new System.Windows.Forms.Padding(4);
            this.multiplyBtn.Name = "multiplyBtn";
            this.multiplyBtn.Size = new System.Drawing.Size(101, 39);
            this.multiplyBtn.TabIndex = 11;
            this.multiplyBtn.Text = "Multiply";
            this.multiplyBtn.UseVisualStyleBackColor = true;
            this.multiplyBtn.Click += new System.EventHandler(this.multiplyBtn_Click);
            // 
            // divideBtn
            // 
            this.divideBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.divideBtn.Location = new System.Drawing.Point(375, 142);
            this.divideBtn.Margin = new System.Windows.Forms.Padding(4);
            this.divideBtn.Name = "divideBtn";
            this.divideBtn.Size = new System.Drawing.Size(100, 39);
            this.divideBtn.TabIndex = 12;
            this.divideBtn.Text = "Divide";
            this.divideBtn.UseVisualStyleBackColor = true;
            this.divideBtn.Click += new System.EventHandler(this.divideBtn_Click);
            // 
            // inputBox1
            // 
            this.inputBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inputBox1.Location = new System.Drawing.Point(86, 87);
            this.inputBox1.Margin = new System.Windows.Forms.Padding(4);
            this.inputBox1.Name = "inputBox1";
            this.inputBox1.Size = new System.Drawing.Size(57, 24);
            this.inputBox1.TabIndex = 13;
            // 
            // inputBox2
            // 
            this.inputBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inputBox2.Location = new System.Drawing.Point(267, 87);
            this.inputBox2.Margin = new System.Windows.Forms.Padding(4);
            this.inputBox2.Name = "inputBox2";
            this.inputBox2.Size = new System.Drawing.Size(57, 24);
            this.inputBox2.TabIndex = 14;
            // 
            // powerBtn
            // 
            this.powerBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.powerBtn.Location = new System.Drawing.Point(145, 197);
            this.powerBtn.Name = "powerBtn";
            this.powerBtn.Size = new System.Drawing.Size(100, 40);
            this.powerBtn.TabIndex = 15;
            this.powerBtn.Text = "Power";
            this.powerBtn.UseVisualStyleBackColor = true;
            this.powerBtn.Click += new System.EventHandler(this.powerBtn_Click);
            // 
            // sqrRtBtn
            // 
            this.sqrRtBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sqrRtBtn.Location = new System.Drawing.Point(267, 197);
            this.sqrRtBtn.Name = "sqrRtBtn";
            this.sqrRtBtn.Size = new System.Drawing.Size(141, 40);
            this.sqrRtBtn.TabIndex = 16;
            this.sqrRtBtn.Text = "Square Root";
            this.sqrRtBtn.UseVisualStyleBackColor = true;
            this.sqrRtBtn.Click += new System.EventHandler(this.sqrRtBtn_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(541, 321);
            this.Controls.Add(this.sqrRtBtn);
            this.Controls.Add(this.powerBtn);
            this.Controls.Add(this.inputBox2);
            this.Controls.Add(this.inputBox1);
            this.Controls.Add(this.divideBtn);
            this.Controls.Add(this.multiplyBtn);
            this.Controls.Add(this.subtractBtn);
            this.Controls.Add(this.addBtn);
            this.Controls.Add(this.resultLabel);
            this.Controls.Add(this.result);
            this.Controls.Add(this.equalLabel);
            this.Controls.Add(this.input2Label);
            this.Controls.Add(this.operatorLabel);
            this.Controls.Add(this.operatorSign);
            this.Controls.Add(this.input1Label);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label input1Label;
        private System.Windows.Forms.Label operatorSign;
        private System.Windows.Forms.Label operatorLabel;
        private System.Windows.Forms.Label input2Label;
        private System.Windows.Forms.Label equalLabel;
        private System.Windows.Forms.Label result;
        private System.Windows.Forms.Label resultLabel;
        private System.Windows.Forms.Button addBtn;
        private System.Windows.Forms.Button subtractBtn;
        private System.Windows.Forms.Button multiplyBtn;
        private System.Windows.Forms.Button divideBtn;
        private System.Windows.Forms.TextBox inputBox1;
        private System.Windows.Forms.TextBox inputBox2;
        private System.Windows.Forms.Button powerBtn;
        private System.Windows.Forms.Button sqrRtBtn;
    }
}

