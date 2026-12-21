namespace ImageFilters
{
    partial class SettingsForm
    {
        private System.Windows.Forms.Button ok;
        private System.Windows.Forms.Button cancel;

        private void InitializeComponent()
        {
            this.ok = new System.Windows.Forms.Button();
            this.cancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // ok
            this.ok.Name = "ok";
            this.ok.Text = "ОК";
            this.ok.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.ok.Location = new System.Drawing.Point(211, 320);
            this.ok.Size = new System.Drawing.Size(100, 32);
            // cancel
            this.cancel.Name = "cancel";
            this.cancel.Text = "Отмена";
            this.cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancel.Location = new System.Drawing.Point(318, 320);
            this.cancel.Size = new System.Drawing.Size(100, 32);
            // SettingsForm
            this.AcceptButton = this.ok;
            this.CancelButton = this.cancel;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ClientSize = new System.Drawing.Size(438, 370);
            this.Controls.Add(this.ok);
            this.Controls.Add(this.cancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Name = "SettingsForm";
            this.Text = "Настройки";
            this.ResumeLayout(false);
        }
    }
}
