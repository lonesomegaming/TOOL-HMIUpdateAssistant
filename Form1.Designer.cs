namespace OptimateUpdateAssistant
{
    partial class OptimateUpdateAssistant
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
            source = new Label();
            destination = new Label();
            srcText = new TextBox();
            confirm = new Button();
            dstText = new TextBox();
            cancel = new Button();
            dstVerify = new CheckBox();
            srcVerify = new CheckBox();
            SuspendLayout();
            // 
            // source
            // 
            source.AutoSize = true;
            source.CausesValidation = false;
            source.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            source.Location = new Point(14, 10);
            source.Margin = new Padding(4, 0, 4, 0);
            source.Name = "source";
            source.Size = new Size(133, 17);
            source.TabIndex = 1002;
            source.Text = "Updated Runtime";
            // 
            // destination
            // 
            destination.AutoSize = true;
            destination.CausesValidation = false;
            destination.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            destination.Location = new Point(14, 72);
            destination.Margin = new Padding(4, 0, 4, 0);
            destination.Name = "destination";
            destination.Size = new Size(143, 17);
            destination.TabIndex = 1001;
            destination.Text = "Runtime to Update";
            // 
            // srcText
            // 
            srcText.AutoCompleteMode = AutoCompleteMode.Suggest;
            srcText.AutoCompleteSource = AutoCompleteSource.FileSystemDirectories;
            srcText.Cursor = Cursors.Hand;
            srcText.Location = new Point(14, 33);
            srcText.Margin = new Padding(4, 3, 4, 3);
            srcText.Name = "srcText";
            srcText.ReadOnly = true;
            srcText.ShortcutsEnabled = false;
            srcText.Size = new Size(606, 23);
            srcText.TabIndex = 999;
            srcText.TabStop = false;
            srcText.Text = "C:\\Users\\sysele\\Desktop\\**Update Folder Path**";
            srcText.Click += SrcPick;
            // 
            // confirm
            // 
            confirm.Location = new Point(504, 136);
            confirm.Margin = new Padding(4, 3, 4, 3);
            confirm.Name = "confirm";
            confirm.Size = new Size(117, 27);
            confirm.TabIndex = 1;
            confirm.Text = "Update";
            confirm.UseVisualStyleBackColor = true;
            confirm.Click += Confirm_Click;
            // 
            // dstText
            // 
            dstText.AutoCompleteMode = AutoCompleteMode.Suggest;
            dstText.AutoCompleteSource = AutoCompleteSource.FileSystemDirectories;
            dstText.Cursor = Cursors.Hand;
            dstText.Location = new Point(14, 95);
            dstText.Margin = new Padding(4, 3, 4, 3);
            dstText.Name = "dstText";
            dstText.ReadOnly = true;
            dstText.ShortcutsEnabled = false;
            dstText.Size = new Size(606, 23);
            dstText.TabIndex = 1000;
            dstText.TabStop = false;
            dstText.Text = "C:\\Users\\Public\\Documents\\zenon_Projects\\**Project Path**";
            dstText.Click += DstPick;
            // 
            // cancel
            // 
            cancel.Location = new Point(14, 136);
            cancel.Margin = new Padding(4, 3, 4, 3);
            cancel.Name = "cancel";
            cancel.Size = new Size(117, 27);
            cancel.TabIndex = 0;
            cancel.Text = "Cancel";
            cancel.UseVisualStyleBackColor = true;
            cancel.Click += Cancel_Click;
            // 
            // dstVerify
            // 
            dstVerify.AutoCheck = false;
            dstVerify.AutoSize = true;
            dstVerify.CausesValidation = false;
            dstVerify.CheckAlign = ContentAlignment.MiddleRight;
            dstVerify.Location = new Point(550, 72);
            dstVerify.Margin = new Padding(4, 3, 4, 3);
            dstVerify.Name = "dstVerify";
            dstVerify.Size = new Size(65, 19);
            dstVerify.TabIndex = 1;
            dstVerify.TabStop = false;
            dstVerify.Text = "Verified";
            dstVerify.UseVisualStyleBackColor = true;
            // 
            // srcVerify
            // 
            srcVerify.AutoCheck = false;
            srcVerify.AutoSize = true;
            srcVerify.CausesValidation = false;
            srcVerify.CheckAlign = ContentAlignment.MiddleRight;
            srcVerify.Location = new Point(550, 10);
            srcVerify.Margin = new Padding(4, 3, 4, 3);
            srcVerify.Name = "srcVerify";
            srcVerify.Size = new Size(65, 19);
            srcVerify.TabIndex = 0;
            srcVerify.TabStop = false;
            srcVerify.Text = "Verified";
            srcVerify.UseVisualStyleBackColor = true;
            // 
            // OptimateUpdateAssistant
            // 
            AcceptButton = confirm;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = cancel;
            ClientSize = new Size(635, 177);
            Controls.Add(srcVerify);
            Controls.Add(dstVerify);
            Controls.Add(srcText);
            Controls.Add(dstText);
            Controls.Add(destination);
            Controls.Add(confirm);
            Controls.Add(cancel);
            Controls.Add(source);
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "OptimateUpdateAssistant";
            Text = "Optimate Update Assistant";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox srcText;
        private System.Windows.Forms.Button confirm;
        private System.Windows.Forms.TextBox dstText;
        private System.Windows.Forms.Button cancel;
        private System.Windows.Forms.Label source;
        private System.Windows.Forms.Label destination;
        private System.Windows.Forms.CheckBox dstVerify;
        private System.Windows.Forms.CheckBox srcVerify;
    }
}

