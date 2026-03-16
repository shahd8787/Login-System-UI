namespace Login_project
{
    partial class Sign_Form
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
            this.label1 = new System.Windows.Forms.Label();
            this.txt_password2 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_Email2 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_FirstN = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_LastN = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Rid_btn_Remeber = new System.Windows.Forms.RadioButton();
            this.btn_continue2 = new System.Windows.Forms.Button();
            this.btn_have_account = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Al-Mohanad Bold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(48, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(301, 46);
            this.label1.TabIndex = 1;
            this.label1.Text = "Create an account";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // txt_password2
            // 
            this.txt_password2.Location = new System.Drawing.Point(57, 304);
            this.txt_password2.Name = "txt_password2";
            this.txt_password2.Size = new System.Drawing.Size(270, 26);
            this.txt_password2.TabIndex = 15;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.SteelBlue;
            this.label5.Location = new System.Drawing.Point(53, 281);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(78, 20);
            this.label5.TabIndex = 14;
            this.label5.Text = "Password";
            // 
            // txt_Email2
            // 
            this.txt_Email2.Location = new System.Drawing.Point(57, 235);
            this.txt_Email2.Name = "txt_Email2";
            this.txt_Email2.Size = new System.Drawing.Size(270, 26);
            this.txt_Email2.TabIndex = 13;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.SteelBlue;
            this.label4.Location = new System.Drawing.Point(53, 212);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 20);
            this.label4.TabIndex = 12;
            this.label4.Text = "Email";
            // 
            // txt_FirstN
            // 
            this.txt_FirstN.Location = new System.Drawing.Point(57, 171);
            this.txt_FirstN.Name = "txt_FirstN";
            this.txt_FirstN.Size = new System.Drawing.Size(115, 26);
            this.txt_FirstN.TabIndex = 17;
            this.txt_FirstN.TextChanged += new System.EventHandler(this.txt_FirstN_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.SteelBlue;
            this.label2.Location = new System.Drawing.Point(53, 148);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 17);
            this.label2.TabIndex = 16;
            this.label2.Text = "First Name";
            // 
            // txt_LastN
            // 
            this.txt_LastN.Location = new System.Drawing.Point(215, 171);
            this.txt_LastN.Name = "txt_LastN";
            this.txt_LastN.Size = new System.Drawing.Size(112, 26);
            this.txt_LastN.TabIndex = 19;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.SteelBlue;
            this.label3.Location = new System.Drawing.Point(211, 148);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 17);
            this.label3.TabIndex = 18;
            this.label3.Text = "Last Name";
            // 
            // Rid_btn_Remeber
            // 
            this.Rid_btn_Remeber.AutoSize = true;
            this.Rid_btn_Remeber.BackColor = System.Drawing.Color.Transparent;
            this.Rid_btn_Remeber.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Rid_btn_Remeber.Location = new System.Drawing.Point(56, 348);
            this.Rid_btn_Remeber.Name = "Rid_btn_Remeber";
            this.Rid_btn_Remeber.Size = new System.Drawing.Size(125, 21);
            this.Rid_btn_Remeber.TabIndex = 20;
            this.Rid_btn_Remeber.TabStop = true;
            this.Rid_btn_Remeber.Text = "Remember me";
            this.Rid_btn_Remeber.UseVisualStyleBackColor = false;
            // 
            // btn_continue2
            // 
            this.btn_continue2.BackColor = System.Drawing.Color.Transparent;
            this.btn_continue2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_continue2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_continue2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_continue2.ForeColor = System.Drawing.Color.White;
            this.btn_continue2.Location = new System.Drawing.Point(141, 375);
            this.btn_continue2.Name = "btn_continue2";
            this.btn_continue2.Size = new System.Drawing.Size(96, 51);
            this.btn_continue2.TabIndex = 21;
            this.btn_continue2.Text = "Continue";
            this.btn_continue2.UseVisualStyleBackColor = false;
            this.btn_continue2.Click += new System.EventHandler(this.btn_continue2_Click);
            // 
            // btn_have_account
            // 
            this.btn_have_account.BackColor = System.Drawing.Color.Transparent;
            this.btn_have_account.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btn_have_account.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_have_account.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_have_account.ForeColor = System.Drawing.Color.CornflowerBlue;
            this.btn_have_account.Location = new System.Drawing.Point(41, 93);
            this.btn_have_account.Name = "btn_have_account";
            this.btn_have_account.Size = new System.Drawing.Size(206, 52);
            this.btn_have_account.TabIndex = 22;
            this.btn_have_account.Text = "Already have an account";
            this.btn_have_account.UseVisualStyleBackColor = false;
            this.btn_have_account.Click += new System.EventHandler(this.btn_have_account_Click);
            // 
            // Sign_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Login_project.Properties.Resources.new_design_gemini_1_03;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(865, 517);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_have_account);
            this.Controls.Add(this.btn_continue2);
            this.Controls.Add(this.Rid_btn_Remeber);
            this.Controls.Add(this.txt_LastN);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_FirstN);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_password2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_Email2);
            this.Controls.Add(this.label4);
            this.Name = "Sign_Form";
            this.Text = "Sign in";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_password2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_Email2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_FirstN;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_LastN;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton Rid_btn_Remeber;
        private System.Windows.Forms.Button btn_continue2;
        private System.Windows.Forms.Button btn_have_account;
    }
}