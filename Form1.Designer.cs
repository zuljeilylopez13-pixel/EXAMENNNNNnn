namespace EXAMENNNNNnn
{
    partial class Textnota1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
			this.button1 = new System.Windows.Forms.Button();
			this.textusr = new System.Windows.Forms.TextBox();
			this.txtcontra = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(397, 56);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(75, 23);
			this.button1.TabIndex = 0;
			this.button1.Text = "ingresar ";
			this.button1.UseVisualStyleBackColor = true;
			// 
			// textusr
			// 
			this.textusr.Location = new System.Drawing.Point(373, 192);
			this.textusr.Name = "textusr";
			this.textusr.Size = new System.Drawing.Size(100, 22);
			this.textusr.TabIndex = 1;
			this.textusr.TextChanged += new System.EventHandler(this.textusr_TextChanged);
			// 
			// txtcontra
			// 
			this.txtcontra.Location = new System.Drawing.Point(410, 256);
			this.txtcontra.Name = "txtcontra";
			this.txtcontra.Size = new System.Drawing.Size(100, 22);
			this.txtcontra.TabIndex = 2;
			// 
			// Textnota1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.txtcontra);
			this.Controls.Add(this.textusr);
			this.Controls.Add(this.button1);
			this.Name = "Textnota1";
			this.Text = "Form1";
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textusr;
        private System.Windows.Forms.TextBox txtcontra;
    }
}

