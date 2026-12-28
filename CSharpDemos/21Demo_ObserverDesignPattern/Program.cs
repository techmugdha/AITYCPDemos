namespace _21Demo_ObserverDesignPattern
{
    // Observer Design Pattern :
    // Observer / Subscriber: : Users who subscribe to the channel
    // Subject / Publisher : YouTube Channel
    //When a new video is uploaded, all subscribers automatically receive a notification.
    internal class Program
    {
        static void Main(string[] args)
        {
            var channel = new YouTubeChannel("Bonaventure Systems");

            var john = new Subscriber("John");
            var alice = new Subscriber("Alice");
            var david = new Subscriber("David");

            // Subscribe
            channel.NewVideoUploaded += john.ReceiveNotification;
            channel.NewVideoUploaded += alice.ReceiveNotification;
            channel.NewVideoUploaded += david.ReceiveNotification;

            channel.UploadVideo("Observer Design Pattern in C#");

            Console.WriteLine("\nAlice unsubscribes...\n");
            channel.NewVideoUploaded -= alice.ReceiveNotification;

            channel.UploadVideo("Factory Design Pattern in C#");

            Console.ReadKey();

        }
    }
    // Observer
    public class Subscriber
    {
        private string _Name;

        public Subscriber(string nm)
        {
            _Name = nm;
        }

        public void ReceiveNotification(string videoTitle)
        {
            Console.WriteLine(
                $"{_Name} : you have received notification : New Video uploaded - {videoTitle}");
        }
    }

    // Publisher / Subject
    public class YouTubeChannel
    {
        private string _ChannelName;
        public YouTubeChannel(string channelname)
        {
            _ChannelName = channelname;
        }

        // Delegate
        public delegate void VideoUploadedHandler(string videoTitle);

        // Event
        public event VideoUploadedHandler NewVideoUploaded;

        public void UploadVideo(string videoTitle)
        {
            Console.WriteLine($"\n{_ChannelName} uploaded a new video : {videoTitle}");
            
            // You can invoke an event here if there is a valid coupling with delegate happened prior to this. 
            //NewVideoUploaded() 
            //if(NewVideoUploaded != null)

            NewVideoUploaded?.Invoke(videoTitle);
        }

    }
}
