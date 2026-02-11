namespace Cronómetro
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
            components = new System.ComponentModel.Container();
            lblCronometro = new Label();
            btnInicio = new Button();
            btnDetener = new Button();
            btnReiniciar = new Button();
            Cronometro = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // lblCronometro
            // 
            lblCronometro.AutoSize = true;
            lblCronometro.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCronometro.Location = new Point(77, 123);
            lblCronometro.Name = "lblCronometro";
            lblCronometro.Size = new Size(326, 96);
            lblCronometro.TabIndex = 0;
            lblCronometro.Text = "00.00.00";
            lblCronometro.Click += lblCronometro_Click;
            // 
            // btnInicio
            // 
            btnInicio.Location = new Point(39, 289);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(112, 34);
            btnInicio.TabIndex = 1;
            btnInicio.Text = "Iniciar";
            btnInicio.UseVisualStyleBackColor = true;
            btnInicio.Click += btnInicio_Click;
            // 
            // btnDetener
            // 
            btnDetener.Location = new Point(188, 291);
            btnDetener.Name = "btnDetener";
            btnDetener.Size = new Size(112, 34);
            btnDetener.TabIndex = 2;
            btnDetener.Text = "Detener";
            btnDetener.UseVisualStyleBackColor = true;
            btnDetener.Click += btnDetener_Click;
            // 
            // btnReiniciar
            // 
            btnReiniciar.Location = new Point(334, 291);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(112, 34);
            btnReiniciar.TabIndex = 3;
            btnReiniciar.Text = "Reiniciar";
            btnReiniciar.UseVisualStyleBackColor = true;
            btnReiniciar.Click += btnReiniciar_Click;
            // 
            // Cronometro
            // 
            Cronometro.Interval = 200;
            Cronometro.Tick += Cronometro_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(501, 366);
            Controls.Add(btnReiniciar);
            Controls.Add(btnDetener);
            Controls.Add(btnInicio);
            Controls.Add(lblCronometro);
            Name = "Form1";
            Text = "Cronómetro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer tmrCronometro;
        private Label lblCronometro;
        private Button btnInicio;
        private Button btnDetener;
        private Button btnReiniciar;
        private System.Windows.Forms.Timer Cronometro;
    }
}
