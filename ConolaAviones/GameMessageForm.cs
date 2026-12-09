using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AirTrafficSimForms
{
    // =====================================================================
    // [EXTRA] Training mode (Emma). Not part of the compulsory V3.
    // Big coloured message of the game (how to play, game over...).
    // =====================================================================
    // AI NOTE: written with Claude (Anthropic). Prompt: "make the messages of the game nicer". Reviewed by Emma.
    public partial class GameMessageForm : Form
    {
        public GameMessageForm()
        {
            InitializeComponent();
        }

        // Writes the message and adapts the height of the form to the text.
        // bigText "" hides the big line. If playAgain, the Play again button returns DialogResult.Retry.
        public void SetMessage(string title, string subtitle, string text, string bigText, Color color, string buttonText, bool playAgain)
        {
            labelTitle.Text = title;
            labelSubtitle.Text = subtitle;
            labelText.Text = text;
            labelBig.Text = bigText;
            labelBig.ForeColor = Color.White;
            panelHeader.BackColor = color;
            OkBtn.Text = buttonText;
            OkBtn.BackColor = color;

            labelText.Height = labelText.GetPreferredSize(new Size(labelText.Width, 0)).Height;
            int bottom = labelText.Bottom + 20;

            labelBig.Visible = bigText != "";
            if (labelBig.Visible)
            {
                labelBig.Top = bottom;
                bottom = labelBig.Bottom + 20;
            }

            PlayAgainBtn.Top = bottom;
            OkBtn.Top = bottom;
            PlayAgainBtn.Visible = playAgain;
            if (!playAgain)
            {
                OkBtn.Left = (this.ClientSize.Width - OkBtn.Width) / 2;
            }

            this.ClientSize = new Size(this.ClientSize.Width, OkBtn.Bottom + 25);
        }
    }
}
