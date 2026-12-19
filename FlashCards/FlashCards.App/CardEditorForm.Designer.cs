namespace FlashCards.App
{
    partial class CardEditorForm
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
            this.lblQuestion = new System.Windows.Forms.Label();
            this.tbQuestion = new System.Windows.Forms.TextBox();
            this.lblAnswer = new System.Windows.Forms.Label();
            this.tbAnswer = new System.Windows.Forms.TextBox();
            this.lblPicture = new System.Windows.Forms.Label();
            this.btnImage = new System.Windows.Forms.Button();
            this.btnClearImage = new System.Windows.Forms.Button();
            this.lblImagePath = new System.Windows.Forms.Label();
            this.pbImage = new System.Windows.Forms.PictureBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbImage)).BeginInit();
            this.SuspendLayout();
            // 
            // lblQuestion
            // 
            this.lblQuestion.Location = new System.Drawing.Point(12, 12);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(60, 15);
            this.lblQuestion.Text = "Вопрос:";
            this.lblQuestion.AutoSize = true;
            this.lblQuestion.TabIndex = 0;
            // 
            // tbQuestion
            // 
            this.tbQuestion.Location = new System.Drawing.Point(12, 32);
            this.tbQuestion.Name = "tbQuestion";
            this.tbQuestion.Size = new System.Drawing.Size(496, 80);
            this.tbQuestion.Multiline = true;
            this.tbQuestion.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbQuestion.TabIndex = 1;
            // 
            // lblAnswer
            // 
            this.lblAnswer.Location = new System.Drawing.Point(12, 122);
            this.lblAnswer.Name = "lblAnswer";
            this.lblAnswer.Size = new System.Drawing.Size(60, 15);
            this.lblAnswer.Text = "Ответ:";
            this.lblAnswer.AutoSize = true;
            this.lblAnswer.TabIndex = 2;
            // 
            // tbAnswer
            // 
            this.tbAnswer.Location = new System.Drawing.Point(12, 142);
            this.tbAnswer.Name = "tbAnswer";
            this.tbAnswer.Size = new System.Drawing.Size(496, 80);
            this.tbAnswer.Multiline = true;
            this.tbAnswer.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tbAnswer.TabIndex = 3;
            // 
            // lblPicture
            // 
            this.lblPicture.Location = new System.Drawing.Point(12, 234);
            this.lblPicture.Name = "lblPicture";
            this.lblPicture.Size = new System.Drawing.Size(200, 15);
            this.lblPicture.Text = "Картинка (необязательно):";
            this.lblPicture.AutoSize = true;
            this.lblPicture.TabIndex = 4;
            // 
            // btnImage
            // 
            this.btnImage.Location = new System.Drawing.Point(12, 254);
            this.btnImage.Name = "btnImage";
            this.btnImage.Size = new System.Drawing.Size(150, 27);
            this.btnImage.Text = "Выбрать картинку…";
            this.btnImage.UseVisualStyleBackColor = true;
            this.btnImage.TabIndex = 5;
            this.btnImage.Click += new System.EventHandler(this.btnImage_Click);
            // 
            // btnClearImage
            // 
            this.btnClearImage.Location = new System.Drawing.Point(170, 254);
            this.btnClearImage.Name = "btnClearImage";
            this.btnClearImage.Size = new System.Drawing.Size(90, 27);
            this.btnClearImage.Text = "Убрать";
            this.btnClearImage.UseVisualStyleBackColor = true;
            this.btnClearImage.TabIndex = 6;
            this.btnClearImage.Click += new System.EventHandler(this.btnClearImage_Click);
            // 
            // lblImagePath
            // 
            this.lblImagePath.Location = new System.Drawing.Point(270, 259);
            this.lblImagePath.Name = "lblImagePath";
            this.lblImagePath.Size = new System.Drawing.Size(238, 15);
            this.lblImagePath.Text = "нет";
            this.lblImagePath.AutoEllipsis = true;
            this.lblImagePath.TabIndex = 7;
            // 
            // pbImage
            // 
            this.pbImage.Location = new System.Drawing.Point(12, 290);
            this.pbImage.Name = "pbImage";
            this.pbImage.Size = new System.Drawing.Size(240, 100);
            this.pbImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbImage.TabStop = false;
            this.pbImage.TabIndex = 8;
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(338, 362);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(80, 28);
            this.btnOk.Text = "ОК";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.TabIndex = 9;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(428, 362);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(80, 28);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.TabIndex = 10;
            // 
            // CardEditorForm
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 402);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CardEditorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Карточка";
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.pbImage);
            this.Controls.Add(this.lblImagePath);
            this.Controls.Add(this.btnClearImage);
            this.Controls.Add(this.btnImage);
            this.Controls.Add(this.lblPicture);
            this.Controls.Add(this.tbAnswer);
            this.Controls.Add(this.lblAnswer);
            this.Controls.Add(this.tbQuestion);
            this.Controls.Add(this.lblQuestion);
            ((System.ComponentModel.ISupportInitialize)(this.pbImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.TextBox tbQuestion;
        private System.Windows.Forms.Label lblAnswer;
        private System.Windows.Forms.TextBox tbAnswer;
        private System.Windows.Forms.Label lblPicture;
        private System.Windows.Forms.Button btnImage;
        private System.Windows.Forms.Button btnClearImage;
        private System.Windows.Forms.Label lblImagePath;
        private System.Windows.Forms.PictureBox pbImage;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
    }
}
