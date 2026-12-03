using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Game.Service;

public class InputValue : Form
{
	private IContainer components = null;

	public Label label1;

	private Button btn_Ok;

	public TextBox txtValue;

	public int values { get; private set; }

	public InputValue()
	{
		InitializeComponent();
		base.StartPosition = FormStartPosition.CenterScreen;
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
	}

	private void btnOK_Click(object sender, EventArgs e)
	{
		values = Convert.ToInt32(txtValue.Text);
		base.DialogResult = DialogResult.OK;
		Close();
	}

	private void txtUsername_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			values = Convert.ToInt32(txtValue.Text);
			e.SuppressKeyPress = true;
			base.DialogResult = DialogResult.OK;
			Close();
		}
	}

	private void txtValue_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
		{
			e.Handled = true;
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.label1 = new System.Windows.Forms.Label();
		this.btn_Ok = new System.Windows.Forms.Button();
		this.txtValue = new System.Windows.Forms.TextBox();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.Font = new System.Drawing.Font("Arial Black", 11f, System.Drawing.FontStyle.Bold);
		this.label1.Location = new System.Drawing.Point(12, 39);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(117, 22);
		this.label1.TabIndex = 2;
		this.label1.Text = "Nhập giá trị :";
		this.btn_Ok.AutoSize = true;
		this.btn_Ok.Font = new System.Drawing.Font("Arial Black", 11f, System.Drawing.FontStyle.Bold);
		this.btn_Ok.Location = new System.Drawing.Point(268, 70);
		this.btn_Ok.Name = "btn_Ok";
		this.btn_Ok.Size = new System.Drawing.Size(64, 32);
		this.btn_Ok.TabIndex = 4;
		this.btn_Ok.Text = "OK";
		this.btn_Ok.UseVisualStyleBackColor = true;
		this.btn_Ok.Click += new System.EventHandler(btnOK_Click);
		this.txtValue.Font = new System.Drawing.Font("Arial Black", 11f, System.Drawing.FontStyle.Bold);
		this.txtValue.Location = new System.Drawing.Point(135, 36);
		this.txtValue.Name = "txtValue";
		this.txtValue.Size = new System.Drawing.Size(197, 28);
		this.txtValue.TabIndex = 3;
		this.txtValue.KeyDown += new System.Windows.Forms.KeyEventHandler(txtUsername_KeyDown);
		this.txtValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(txtValue_KeyPress);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(382, 105);
		base.Controls.Add(this.btn_Ok);
		base.Controls.Add(this.txtValue);
		base.Controls.Add(this.label1);
		base.Name = "InputValue";
		this.Text = "InputValue";
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
