namespace WinFormsApp1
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
            label1 = new Label();
            bntadd = new Button();
            btnedit = new Button();
            bntdelete = new Button();
            Clientstable = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)Clientstable).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(49, 28);
            label1.Name = "label1";
            label1.Size = new Size(804, 25);
            label1.TabIndex = 0;
            label1.Text = "List of Clients";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // bntadd
            // 
            bntadd.Location = new Point(28, 92);
            bntadd.Name = "bntadd";
            bntadd.Size = new Size(94, 29);
            bntadd.TabIndex = 1;
            bntadd.Text = "Add Clients";
            bntadd.UseVisualStyleBackColor = true;
            bntadd.Click += bntadd_Click;
            // 
            // btnedit
            // 
            btnedit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnedit.Location = new Point(560, 95);
            btnedit.Name = "btnedit";
            btnedit.Size = new Size(122, 29);
            btnedit.TabIndex = 2;
            btnedit.Text = "Edit client";
            btnedit.UseVisualStyleBackColor = true;
            btnedit.Click += btnedit_Click;
            // 
            // bntdelete
            // 
            bntdelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            bntdelete.Location = new Point(710, 95);
            bntdelete.Name = "bntdelete";
            bntdelete.Size = new Size(119, 29);
            bntdelete.TabIndex = 3;
            bntdelete.Text = "Delete client";
            bntdelete.UseVisualStyleBackColor = true;
            bntdelete.Click += bntdelete_Click;
            // 
            // Clientstable
            // 
            Clientstable.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Clientstable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Clientstable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Clientstable.Location = new Point(12, 168);
            Clientstable.MultiSelect = false;
            Clientstable.Name = "Clientstable";
            Clientstable.RowHeadersVisible = false;
            Clientstable.RowHeadersWidth = 51;
            Clientstable.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Clientstable.Size = new Size(841, 367);
            Clientstable.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(865, 547);
            Controls.Add(Clientstable);
            Controls.Add(bntdelete);
            Controls.Add(btnedit);
            Controls.Add(bntadd);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Client Manager";
            ((System.ComponentModel.ISupportInitialize)Clientstable).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button bntadd;
        private Button btnedit;
        private Button bntdelete;
        private DataGridView Clientstable;
    }
}
