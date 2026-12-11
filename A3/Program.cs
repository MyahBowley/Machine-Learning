using Microsoft.ML;
using System.Xml.Linq;

namespace A3
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());







            //ApplicationConfiguration.Initialize();
            //Application.Run(new Form1());

            //var mlContext = new MLContext();

            //var data = mlContext.Data.LoadFromTextFile<SentimentData>(
            //    "Data/sentimentdataset.tsv",
            //    hasHeader: true,
            //    separatorChar: '\t');

            //var split = mlContext.Data.TrainTestSplit(data, testFraction: 0.2);

            //var pipeline = mlContext.Transforms.Text.FeaturizeText(
            //    outputColumnName: "Features",
            //    inputColumnName: nameof(SentimentData.SentimentText))
            //.Append(mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(
            //    labelColumnName: nameof(SentimentData.Sentiment)));

            //var predictions = model.Transform(split.TestSet);

            //var metrics = mlContext.BinaryClassification.Evaluate(predictions);

            //Console.WriteLine($"Accuracy: {metrics.Accuracy}");
            //Console.WriteLine($"F1 Score: {metrics.F1Score}");
            //Console.WriteLine($"AUC: {metrics.AreaUnderRocCurve}");

            //mlContext.Model.Save(
            //    model,
            //    data.Schema,
            //    "sentimentModel.zip");

            //// Prediction Code
            //var predictor =
            //    mlContext.Model.CreatePredictionEngine
            //    <SentimentData, SentimentPrediction>(model);

            //var result = predictor.Predict(
            //    new SentimentData
            //    {
            //        SentimentText = txtComment.Text
            //    });

            //lblResult.Text =
            //    result.Prediction
            //        ? "Positive"
            //        : "Negative";

            // Implement Retraining

        }
    }
}