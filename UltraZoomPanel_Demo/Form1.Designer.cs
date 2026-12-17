
namespace UltraZoomPanel_Demo
{
    partial class Form1
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.ultraZoomPanel1 = new Infragistics.Win.Misc.UltraZoomPanel();
            this.ultraLabel1 = new Infragistics.Win.Misc.UltraLabel();
            this.ultraButton1 = new Infragistics.Win.Misc.UltraButton();
            this.ultraButton2 = new Infragistics.Win.Misc.UltraButton();
            this.ultraButton3 = new Infragistics.Win.Misc.UltraButton();
            this.ultraLabel2 = new Infragistics.Win.Misc.UltraLabel();
            ((System.ComponentModel.ISupportInitialize)(this.ultraZoomPanel1)).BeginInit();
            this.ultraZoomPanel1.ClientArea.SuspendLayout();
            this.ultraZoomPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ultraZoomPanel1
            // 
            this.ultraZoomPanel1.AutoScrollMinSize = new System.Drawing.Size(487, 272);
            // 
            // ultraZoomPanel1.ClientArea
            // 
            this.ultraZoomPanel1.ClientArea.Controls.Add(this.ultraLabel1);
            this.ultraZoomPanel1.ClientArea.Controls.Add(this.ultraButton1);
            this.ultraZoomPanel1.Location = new System.Drawing.Point(56, 32);
            this.ultraZoomPanel1.Name = "ultraZoomPanel1";
            this.ultraZoomPanel1.Size = new System.Drawing.Size(487, 272);
            this.ultraZoomPanel1.TabIndex = 0;
            // 
            // ultraLabel1
            // 
            this.ultraLabel1.Location = new System.Drawing.Point(27, 122);
            this.ultraLabel1.Name = "ultraLabel1";
            this.ultraLabel1.Size = new System.Drawing.Size(131, 46);
            this.ultraLabel1.TabIndex = 1;
            this.ultraLabel1.Text = "ラベル";
            // 
            // ultraButton1
            // 
            this.ultraButton1.Location = new System.Drawing.Point(27, 29);
            this.ultraButton1.Name = "ultraButton1";
            this.ultraButton1.Size = new System.Drawing.Size(131, 42);
            this.ultraButton1.TabIndex = 0;
            this.ultraButton1.Text = "ボタン";
            // 
            // ultraButton2
            // 
            this.ultraButton2.Location = new System.Drawing.Point(56, 331);
            this.ultraButton2.Name = "ultraButton2";
            this.ultraButton2.Size = new System.Drawing.Size(102, 50);
            this.ultraButton2.TabIndex = 1;
            this.ultraButton2.Text = "拡大";
            this.ultraButton2.Click += new System.EventHandler(this.ultraButton2_Click);
            // 
            // ultraButton3
            // 
            this.ultraButton3.Location = new System.Drawing.Point(217, 331);
            this.ultraButton3.Name = "ultraButton3";
            this.ultraButton3.Size = new System.Drawing.Size(112, 50);
            this.ultraButton3.TabIndex = 2;
            this.ultraButton3.Text = "リセット";
            this.ultraButton3.Click += new System.EventHandler(this.ultraButton3_Click);
            // 
            // ultraLabel2
            // 
            this.ultraLabel2.Location = new System.Drawing.Point(56, 3);
            this.ultraLabel2.Name = "ultraLabel2";
            this.ultraLabel2.Size = new System.Drawing.Size(158, 23);
            this.ultraLabel2.TabIndex = 3;
            this.ultraLabel2.Text = "UltraZoomPanel デモ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ultraLabel2);
            this.Controls.Add(this.ultraButton3);
            this.Controls.Add(this.ultraButton2);
            this.Controls.Add(this.ultraZoomPanel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ultraZoomPanel1.ClientArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ultraZoomPanel1)).EndInit();
            this.ultraZoomPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Infragistics.Win.Misc.UltraZoomPanel ultraZoomPanel1;
        private Infragistics.Win.Misc.UltraButton ultraButton1;
        private Infragistics.Win.Misc.UltraLabel ultraLabel1;
        private Infragistics.Win.Misc.UltraButton ultraButton2;
        private Infragistics.Win.Misc.UltraButton ultraButton3;
        private Infragistics.Win.Misc.UltraLabel ultraLabel2;
    }
}

