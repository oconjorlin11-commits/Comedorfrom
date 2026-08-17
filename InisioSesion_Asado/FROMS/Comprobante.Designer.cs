namespace InisioSesion_Asado.FROMS
{
    partial class Comprobante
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
            this.txtComprobante = new System.Windows.Forms.TextBox();
            this.btnguardarComprobante = new System.Windows.Forms.Button();
            this.btnCerrarComprobante = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtComprobante
            // 
            this.txtComprobante.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(241)))));
            this.txtComprobante.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComprobante.Location = new System.Drawing.Point(12, 34);
            this.txtComprobante.Multiline = true;
            this.txtComprobante.Name = "txtComprobante";
            this.txtComprobante.Size = new System.Drawing.Size(522, 633);
            this.txtComprobante.TabIndex = 0;
            // 
            // btnguardarComprobante
            // 
            this.btnguardarComprobante.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(40)))), ((int)(((byte)(35)))));
            this.btnguardarComprobante.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnguardarComprobante.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnguardarComprobante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(241)))));
            this.btnguardarComprobante.Location = new System.Drawing.Point(12, 683);
            this.btnguardarComprobante.Name = "btnguardarComprobante";
            this.btnguardarComprobante.Size = new System.Drawing.Size(200, 47);
            this.btnguardarComprobante.TabIndex = 11;
            this.btnguardarComprobante.Text = "Guardar Como Archivo";
            this.btnguardarComprobante.UseVisualStyleBackColor = false;
            // 
            // btnCerrarComprobante
            // 
            this.btnCerrarComprobante.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(40)))), ((int)(((byte)(35)))));
            this.btnCerrarComprobante.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCerrarComprobante.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrarComprobante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(241)))));
            this.btnCerrarComprobante.Location = new System.Drawing.Point(407, 683);
            this.btnCerrarComprobante.Name = "btnCerrarComprobante";
            this.btnCerrarComprobante.Size = new System.Drawing.Size(127, 47);
            this.btnCerrarComprobante.TabIndex = 12;
            this.btnCerrarComprobante.Text = "Cerrar";
            this.btnCerrarComprobante.UseVisualStyleBackColor = false;
            // 
            // Comprobante
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(221)))), ((int)(((byte)(206)))));
            this.ClientSize = new System.Drawing.Size(546, 751);
            this.Controls.Add(this.btnCerrarComprobante);
            this.Controls.Add(this.btnguardarComprobante);
            this.Controls.Add(this.txtComprobante);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Comprobante";
            this.Text = "Comprobante";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtComprobante;
        private System.Windows.Forms.Button btnguardarComprobante;
        private System.Windows.Forms.Button btnCerrarComprobante;
    }
}