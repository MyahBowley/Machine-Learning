using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// DATA CLASSES

namespace A3
{
    internal class SentimentData
    {
        [LoadColumn(0)]
        public bool Sentiment { get; set; }

        [LoadColumn(1)]
        public string SentimentText { get; set; } = string.Empty;

        [LoadColumn(2)]
        public bool LoggedIn { get; set; }
    }

    internal class SentimentPrediction
    {
        [ColumnName("PredictedLabel")]
        public bool Prediction { get; set; }

        public float Probability { get; set; }

        public float Score { get; set; }
    }
}
