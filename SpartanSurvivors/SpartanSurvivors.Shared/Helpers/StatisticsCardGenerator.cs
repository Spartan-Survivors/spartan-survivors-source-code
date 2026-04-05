using System;
using System.Globalization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SpartanSurvivors.Shared;
using Microsoft.Xna.Framework.Content;
using BathrobeCore.BitmapFonts;
using System.Collections.Generic;

#if DESKTOP || TOOLKIT
using System.Windows.Forms;
using System.IO;
#endif

namespace SpartanSurvivors
{
    public class StatisticsCardGenerator
    {
        private readonly GraphicsDevice _graphicsDevice;
        private readonly int _width;
        private readonly int _height;

        private SpriteBatch _spriteBatch;
        private Texture2D _backgroundTexture;
        private Texture2D _difficultyTexture;
        private Texture2D _rankTexture;
        private List<Texture2D> _weaponsTexture = new List<Texture2D>();
        private List<Texture2D> _perksTexture = new List<Texture2D>();
        private BitmapFont _bitmapFont;

        public struct StatisticsCardData
        {
            public string LevelName;
            public string UserName;

            public string Difficulty;
            public string DifficultyIcon;

            public string Rank;
            public string RankIcon;

            public ulong Score;
            public int Kill;
            public int Level;
            public double Duration;

            public List<string> WeaponsIcon;
            public List<string> PerksIcon;
        }

        public StatisticsCardGenerator(GraphicsDevice graphicsDevice, ContentManager content, int width = 800, int height = 450)
        {
            _graphicsDevice = graphicsDevice;
            _width = width;
            _height = height;

            _spriteBatch = new SpriteBatch(_graphicsDevice);
            _backgroundTexture = ResourceManager.GetInstance().LoadTexture2DFromFile(_graphicsDevice, "UI/Card/background.jpg");

            _bitmapFont = content.Load<BitmapFont>("BitmapFonts/HANDGOTN");
        }

        public void GenerateAndSave(StatisticsCardData data)
        {
            _difficultyTexture = ResourceManager.GetInstance().LoadTexture2DFromFile(_graphicsDevice, data.DifficultyIcon);
            _rankTexture = ResourceManager.GetInstance().LoadTexture2DFromFile(_graphicsDevice, data.RankIcon);

            data.WeaponsIcon.ForEach(iconPath =>
            {
                var texture = ResourceManager.GetInstance().LoadTexture2DFromFile(_graphicsDevice, iconPath);
                if (texture != null)
                    _weaponsTexture.Add(texture);
            });

            data.PerksIcon.ForEach(iconPath =>
            {
                var texture = ResourceManager.GetInstance().LoadTexture2DFromFile(_graphicsDevice, iconPath);
                if (texture != null)
                    _perksTexture.Add(texture);
            });

            using (var renderTarget = new RenderTarget2D(
                _graphicsDevice,
                _width,
                _height,
                false,
                SurfaceFormat.Color,
                DepthFormat.None))
            {
                _graphicsDevice.SetRenderTarget(renderTarget);
                _graphicsDevice.Clear(Color.Black);

                _spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend);

                // Colors
                var shadowColor = new Color(0, 0, 0, 102);
                var whiteColor = new Color(203, 203, 201);
                var grayColor = new Color(178, 178, 174);
                var blueColor = new Color(38, 149, 254);
                var goldColor = new Color(238, 203, 32);

                // BG
                var bgRect = new Rectangle(0, 0, _width, _height);
                _spriteBatch.Draw(_backgroundTexture, bgRect, Color.White);

                // Texts
                // Haut gauche : Level name
                _spriteBatch.DrawString(_bitmapFont, data.LevelName, new Vector2(24, 20), whiteColor, 0f, Vector2.Zero, 0.3f);

                // Haut droite : Difficulty
                string difficultyText = data.Difficulty; 
                var diffRect = _bitmapFont.GetStringRectangle(difficultyText);
                _spriteBatch.DrawString(_bitmapFont, difficultyText, new Vector2(740 - (diffRect.Width * 0.3f) - 13, 20), whiteColor, 0f, Vector2.Zero, 0.3f);
                _spriteBatch.Draw(_difficultyTexture, new Rectangle(740, 9, 44, 42), Color.White);

                // Pseudo
                _spriteBatch.DrawString(_bitmapFont, data.UserName, new Vector2(101, 121 + 2), shadowColor, 0f, Vector2.Zero, 0.6f);
                _spriteBatch.DrawString(_bitmapFont, data.UserName, new Vector2(101, 121), blueColor, 0f, Vector2.Zero, 0.6f);

                // Grade
                _spriteBatch.DrawString(_bitmapFont, data.Rank, new Vector2(101, 166 + 2), shadowColor, 0f, Vector2.Zero, 0.3f);
                _spriteBatch.DrawString(_bitmapFont, data.Rank, new Vector2(101, 166), grayColor, 0f, Vector2.Zero, 0.3f);
                _spriteBatch.Draw(_rankTexture, new Rectangle(30, 125, 58, 58), Color.White);

                // Score en grand
                var nfi = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
                nfi.NumberGroupSeparator = " ";
                string scoreText = data.Score.ToString("N0", nfi);

                var labelScoreRect = _bitmapFont.GetStringRectangle(scoreText);
                float valueWidth = labelScoreRect.Width * 0.8f;

                _spriteBatch.DrawString(_bitmapFont, scoreText, new Vector2(770f - valueWidth, 112f + 2), shadowColor, 0f, Vector2.Zero, 0.8f);
                _spriteBatch.DrawString(_bitmapFont, scoreText, new Vector2(770f - valueWidth, 112f), goldColor, 0f, Vector2.Zero, 0.8f);

                // Label "Final score"
                _spriteBatch.DrawString(_bitmapFont, "Final score", new Vector2(674, 166 + 2), shadowColor, 0f, Vector2.Zero, 0.3f);
                _spriteBatch.DrawString(_bitmapFont, "Final score", new Vector2(674, 166), grayColor, 0f, Vector2.Zero, 0.3f);

                // Statistiques
                string labelElim = "Elimination: ";
                string valueElim = data.Kill.ToString("#,0", CultureInfo.InvariantCulture).Replace(",", " ");
                _spriteBatch.DrawString(_bitmapFont, labelElim, new Vector2(311, 291 + 2), shadowColor, 0f, Vector2.Zero, 0.3f);
                _spriteBatch.DrawString(_bitmapFont, labelElim, new Vector2(311, 291), whiteColor, 0f, Vector2.Zero, 0.3f);

                // Offset X by label width so value starts just after
                var valueElimRect = _bitmapFont.GetStringRectangle(valueElim); 
                valueWidth = valueElimRect.Width * 0.3f;

                _spriteBatch.DrawString(_bitmapFont, valueElim, new Vector2(489f - valueWidth, 291 + 2), shadowColor, 0f, Vector2.Zero, 0.3f);
                _spriteBatch.DrawString(_bitmapFont, valueElim, new Vector2(489f - valueWidth, 291), blueColor, 0f, Vector2.Zero, 0.3f);

                // Duration
                string labelDur = "Duration: ";

                // Efficient "MM:SS" formatting without allocations
                int totalMilliseconds = (int)data.Duration;
                int totalSeconds = totalMilliseconds / 1000;
                int minutes = totalSeconds / 60;
                int seconds = totalSeconds % 60;
                string valueDur = $"{minutes:D2}:{seconds:D2}";
                _spriteBatch.DrawString(_bitmapFont, labelDur, new Vector2(311, 333 + 2), shadowColor, 0f, Vector2.Zero, 0.3f);
                _spriteBatch.DrawString(_bitmapFont, labelDur, new Vector2(311, 333), whiteColor, 0f, Vector2.Zero, 0.3f);

                var labelDurRect = _bitmapFont.GetStringRectangle(valueDur);
                valueWidth = labelDurRect.Width * 0.3f;

                _spriteBatch.DrawString(_bitmapFont, valueDur, new Vector2(489f - valueWidth, 333 + 2), shadowColor, 0f, Vector2.Zero, 0.3f);
                _spriteBatch.DrawString(_bitmapFont, valueDur, new Vector2(489f - valueWidth, 333), blueColor, 0f, Vector2.Zero, 0.3f);

                // Level
                string labelLvl = "Level: ";
                string valueLvl = data.Level.ToString();
                _spriteBatch.DrawString(_bitmapFont, labelLvl, new Vector2(311, 371 + 2), shadowColor, 0f, Vector2.Zero, 0.3f);
                _spriteBatch.DrawString(_bitmapFont, labelLvl, new Vector2(311, 371), whiteColor, 0f, Vector2.Zero, 0.3f);

                var labelLvlRect = _bitmapFont.GetStringRectangle(valueLvl);
                valueWidth = labelLvlRect.Width * 0.3f;

                _spriteBatch.DrawString(_bitmapFont, valueLvl, new Vector2(489f - valueWidth, 371 + 2), shadowColor, 0f, Vector2.Zero, 0.3f);
                _spriteBatch.DrawString(_bitmapFont, valueLvl, new Vector2(489f - valueWidth, 371), blueColor, 0f, Vector2.Zero, 0.3f);

                // Weapons
                _weaponsTexture.ForEach(x =>
                {
                   int index = _weaponsTexture.IndexOf(x);
                    _spriteBatch.Draw(x, new Rectangle(24 + (index * (26 + 8)), 407, 26, 26), Color.White);
                });

                // Perks
                _perksTexture.Reverse();
                _perksTexture.ForEach(x =>
                {
                    int index = _perksTexture.IndexOf(x);
                    _spriteBatch.Draw(
                        x,
                        new Rectangle((_width - 20 - 26) - (index * (26 + 8)), 407, 26, 26),
                        Color.White
                    );
                });

                _spriteBatch.End();

                _graphicsDevice.SetRenderTarget(null);

                SaveRenderTargetToFile(renderTarget);
            }
        }

        private void SaveRenderTargetToFile(RenderTarget2D renderTarget)
        {
            string timestamp = DateTime.Now.ToString("MM_dd_yyyy_HH_mm", CultureInfo.InvariantCulture);
            string defaultFileName = $"spartan_survivors_{timestamp}.png";

#if DESKTOP || TOOLKIT
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Save the statistics card";
                dialog.FileName = defaultFileName;
                dialog.Filter = "PNG File (*.png)|*.png";
                dialog.DefaultExt = "png";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    using (var stream = File.Create(dialog.FileName))
                    {
                        renderTarget.SaveAsPng(stream, _width, _height);
                    }
                }
            }
#endif
        }
    }
}
