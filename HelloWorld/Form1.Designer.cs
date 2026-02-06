namespace HelloWorld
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
            this.btnClickThis = new System.Windows.Forms.Button();
            this.btnVariable = new System.Windows.Forms.Button();
            this.btnDataTypes = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnClickThis
            // 
            this.btnClickThis.Location = new System.Drawing.Point(36, 139);
            this.btnClickThis.Name = "btnClickThis";
            this.btnClickThis.Size = new System.Drawing.Size(202, 66);
            this.btnClickThis.TabIndex = 0;
            this.btnClickThis.Text = "Go";
            this.btnClickThis.UseVisualStyleBackColor = true;
            this.btnClickThis.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnVariable
            // 
            this.btnVariable.Location = new System.Drawing.Point(394, 139);
            this.btnVariable.Name = "btnVariable";
            this.btnVariable.Size = new System.Drawing.Size(217, 66);
            this.btnVariable.TabIndex = 1;
            this.btnVariable.Text = "Variable Demonstration";
            this.btnVariable.UseVisualStyleBackColor = true;
            this.btnVariable.Click += new System.EventHandler(this.btnVariable_Click);
            // 
            // btnDataTypes
            // 
            this.btnDataTypes.Location = new System.Drawing.Point(36, 310);
            this.btnDataTypes.Name = "btnDataTypes";
            this.btnDataTypes.Size = new System.Drawing.Size(202, 64);
            this.btnDataTypes.TabIndex = 2;
            this.btnDataTypes.Text = "Data Types";
            this.btnDataTypes.UseVisualStyleBackColor = true;
            this.btnDataTypes.Click += new System.EventHandler(this.btnDataTypes_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnDataTypes);
            this.Controls.Add(this.btnVariable);
            this.Controls.Add(this.btnClickThis);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnClickThis;
        private System.Windows.Forms.Button btnVariable;
        private System.Windows.Forms.Button btnDataTypes;
    }
}

