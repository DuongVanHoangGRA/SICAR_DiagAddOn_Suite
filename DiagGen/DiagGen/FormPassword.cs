using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace DiagGen;

[DesignerGenerated]
public class FormPassword : Form
{
	private IContainer components;

	[CompilerGenerated]
	[AccessedThroughProperty("tbPassword")]
	private TextBox _tbPassword;

	[CompilerGenerated]
	[AccessedThroughProperty("ButtonOK")]
	private Button _ButtonOK;

	[CompilerGenerated]
	[AccessedThroughProperty("ButtonCancel")]
	private Button _ButtonCancel;

	internal virtual TextBox tbPassword
	{
		[CompilerGenerated]
		get
		{
			return _tbPassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			KeyEventHandler value2 = tbPassword_KeyDown;
			TextBox textBox = _tbPassword;
			if (textBox != null)
			{
				textBox.KeyDown -= value2;
			}
			_tbPassword = value;
			textBox = _tbPassword;
			if (textBox != null)
			{
				textBox.KeyDown += value2;
			}
		}
	}

	internal virtual Button ButtonOK
	{
		[CompilerGenerated]
		get
		{
			return _ButtonOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ButtonOK_Click;
			Button button = _ButtonOK;
			if (button != null)
			{
				button.Click -= value2;
			}
			_ButtonOK = value;
			button = _ButtonOK;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button ButtonCancel
	{
		[CompilerGenerated]
		get
		{
			return _ButtonCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ButtonCancel = value;
		}
	}

	public string sPassword => "simatico";

	public FormPassword()
	{
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this._tbPassword = new System.Windows.Forms.TextBox();
		this._ButtonOK = new System.Windows.Forms.Button();
		this._ButtonCancel = new System.Windows.Forms.Button();
		base.SuspendLayout();
		this._tbPassword.Location = new System.Drawing.Point(12, 12);
		this._tbPassword.Name = "tbPassword";
		this._tbPassword.PasswordChar = '*';
		this._tbPassword.Size = new System.Drawing.Size(156, 20);
		this._tbPassword.TabIndex = 0;
		this._ButtonOK.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._ButtonOK.DialogResult = System.Windows.Forms.DialogResult.OK;
		this._ButtonOK.FlatAppearance.MouseDownBackColor = System.Drawing.Color.PaleTurquoise;
		this._ButtonOK.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._ButtonOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._ButtonOK.Location = new System.Drawing.Point(92, 40);
		this._ButtonOK.Name = "ButtonOK";
		this._ButtonOK.Size = new System.Drawing.Size(75, 23);
		this._ButtonOK.TabIndex = 2;
		this._ButtonOK.Text = "OK";
		this._ButtonOK.UseVisualStyleBackColor = true;
		this._ButtonCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._ButtonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		this._ButtonCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.PaleTurquoise;
		this._ButtonCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(224, 224, 224);
		this._ButtonCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._ButtonCancel.Location = new System.Drawing.Point(11, 40);
		this._ButtonCancel.Name = "ButtonCancel";
		this._ButtonCancel.Size = new System.Drawing.Size(75, 23);
		this._ButtonCancel.TabIndex = 3;
		this._ButtonCancel.Text = "Abbrechen";
		this._ButtonCancel.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(178, 70);
		base.ControlBox = false;
		base.Controls.Add(this._ButtonOK);
		base.Controls.Add(this._ButtonCancel);
		base.Controls.Add(this._tbPassword);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Name = "FormPassword";
		this.Text = "Enter Password";
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void tbPassword_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return)
		{
			DialogResult = DialogResult.OK;
		}
	}

	private void ButtonOK_Click(object sender, EventArgs e)
	{
		DialogResult = DialogResult.OK;
	}
}
