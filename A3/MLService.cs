using Microsoft.ML;
using Microsoft.ML.Data;
using System.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

// This file handles:
// Loading Data, Training, Evaluating, Predicting, Retraining

namespace A3
{
    internal class MLService
    {
        private readonly MLContext mlContext;
        private ITransformer model;
        private PredictionEngine<SentimentData, SentimentPrediction> predictionEngine;

        public double Accuracy { get; private set; }

        private readonly string dataPath =
            @"SentimentDataset.tsv";

        public MLService()
        {
            mlContext = new MLContext();
            TrainModel();
        }

        public void TrainModel()
        {
            IDataView dataView =
                mlContext.Data.LoadFromTextFile<SentimentData>(
                dataPath,
                separatorChar: '\t',
                hasHeader: true);

            var split =
                mlContext.Data.TrainTestSplit(dataView,
                testFraction: 0.2);

            var pipeline =
                mlContext.Transforms.Text.FeaturizeText(
                    "Features",
                    nameof(SentimentData.SentimentText))
                .Append(
                    mlContext.BinaryClassification.Trainers
                    .SdcaLogisticRegression(
                    labelColumnName:
                    nameof(SentimentData.Sentiment)));

            model = pipeline.Fit(split.TrainSet);

            var predictions =
                model.Transform(split.TestSet);

            var metrics =
                mlContext.BinaryClassification
                .Evaluate(
                    predictions,
                    labelColumnName: nameof(SentimentData.Sentiment));

            Accuracy = metrics.Accuracy;

            predictionEngine =
                mlContext.Model.CreatePredictionEngine
                <SentimentData, SentimentPrediction>(model);
        }

        public SentimentPrediction Predict(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Text cannot be empty.");

            return predictionEngine.Predict(
                new SentimentData
                {
                    SentimentText = text
                });

        }

        public void Retrain(string text, bool sentiment)
        {
            text = text.Replace("\t", " ")
               .Replace("\r", "")
               .Replace("\n", " ");

            string row =
                Environment.NewLine +
                $"{(sentiment ? 1 : 0)}\t{text}\tTRUE";

            File.AppendAllText(dataPath, row);

            TrainModel();

            // text = text.Replace("\t", " ")
            //.Replace("\r", " ")
            //.Replace("\n", " ");

            // string row =
            //     Environment.NewLine +
            //     $"{sentiment}\t{text}\ttrue";

            // File.AppendAllText(dataPath, row);

            // TrainModel();
        }
    }
}