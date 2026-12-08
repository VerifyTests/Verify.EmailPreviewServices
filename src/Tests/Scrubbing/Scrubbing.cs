public class Scrubbing
{
    static readonly string path = ProjectFiles.ProjectDirectory + "Scrubbing";
    // [Test]
    // public void Foo([Matrix] Device device)
    // {
    //     var combine = Path.Combine(path, $"{device}.png");
    //     if (File.Exists(combine))
    //     {
    //         File.Move(combine,combine.Replace(".png",".jpg"));
    //     }
    // }

    [Test]
    [MatrixDataSource]
    public async Task ScrubTesting([Matrix] Device device)
    {
        var fileStream = File.OpenRead(Path.Combine(path, $"{device}.jpg"));
        var scrubbed = await Scrubber.Scrub(fileStream, device);
        await Verify(scrubbed, extension: "webp")
            .UseParameters(device);
    }
}