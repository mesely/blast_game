using System;
using System.Collections.Generic;

namespace BlastGame.Data
{
    public enum LevelItemCode
    {
        Red, Green, Blue, Yellow, Random, VerticalRocket, HorizontalRocket,
        Tnt, Stone, Vase, ChaliceBoxTL, ChaliceBoxTR, ChaliceBoxBL, ChaliceBoxBR
    }

    public static class LevelItemCodeParser
    {
        private static readonly Dictionary<string, LevelItemCode> Map =
            new Dictionary<string, LevelItemCode>(14, StringComparer.Ordinal)
            {
                { "r",    LevelItemCode.Red              },
                { "g",    LevelItemCode.Green            },
                { "b",    LevelItemCode.Blue             },
                { "y",    LevelItemCode.Yellow           },
                { "rand", LevelItemCode.Random           },
                { "vro",  LevelItemCode.VerticalRocket   },
                { "hro",  LevelItemCode.HorizontalRocket },
                { "t",    LevelItemCode.Tnt              },
                { "s",    LevelItemCode.Stone            },
                { "v",    LevelItemCode.Vase             },
                { "cbTL", LevelItemCode.ChaliceBoxTL     },
                { "cbTR", LevelItemCode.ChaliceBoxTR     },
                { "cbBL", LevelItemCode.ChaliceBoxBL     },
                { "cbBR", LevelItemCode.ChaliceBoxBR     },
            };

        public static bool TryParse(string raw, out LevelItemCode code) => Map.TryGetValue(raw, out code);

        /// <summary>Kod, 2x2 kadeh kutusunun dört köşesinden biri mi?</summary>
        public static bool IsChaliceBoxPart(LevelItemCode code)
            => code == LevelItemCode.ChaliceBoxTL || code == LevelItemCode.ChaliceBoxTR
            || code == LevelItemCode.ChaliceBoxBL || code == LevelItemCode.ChaliceBoxBR;

        public static LevelItemCode Parse(string raw, int levelNumber, int index)
        {
            if (raw != null && Map.TryGetValue(raw, out LevelItemCode code)) return code;
            throw new FormatException(
                $"[BlastGame] level_{levelNumber:00}.json: grid[{index}] = '{raw}' is not a known item code. " +
                "Valid codes: r, g, b, y, rand, vro, hro, t, s, v, cbTL, cbTR, cbBL, cbBR.");
        }
    }
}
