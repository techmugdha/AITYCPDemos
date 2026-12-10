//using System;

//namespace Observer_Design_Pattern_Demo
//{
//    //    Observer Design Pattern
//    //    Subject(Publisher): YouTube Channel
//    //Observers(Subscribers) : Users who subscribe to the channel
//    //When a new video is uploaded, all subscribers automatically receive a notification.
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            // Create Publisher
//            var channel = new YouTubeChannel("DotNet Learning");

//            // Create Subscribers
//            var john = new Subscriber("John");
//            var alice = new Subscriber("Alice");
//            var david = new Subscriber("David");

//            // Subscribe
//            channel.Subscribe(john);
//            channel.Subscribe(alice);
//            channel.Subscribe(david);

//            // Upload Video
//            channel.UploadVideo("Observer Design Pattern in C#");

//            Console.WriteLine("\nAlice unsubscribes...\n");
//            channel.Unsubscribe(alice);

//            // Upload another Video
//            channel.UploadVideo("Factory Design Pattern in C#");

//            Console.ReadKey();
//        }
//    }
//    // Observer interface
//    public interface ISubscriber
//    {
//        void Update(string videoTitle);
//    }
//    // Concrete Observer
//    public class Subscriber : ISubscriber
//    {
//        private string _Name;
//        public Subscriber(string nm)
//        {
//            _Name = nm;
//        }
//        public void Update(string videoTitle)
//        {
//            Console.WriteLine($"{_Name} : you received notification : New Video uploaded - {videoTitle}");
//        }
//    }
//    // Subject Interface
//    public interface IChannel
//    {
//        void Subscribe(ISubscriber subscriber);
//        void Unsubscribe(ISubscriber subscriber);
//        void NotifySubscriber(string videoTitle);
//    }

//    // Concreate Subject
//    public class YouTubeChannel : IChannel
//    {
//        private readonly List<ISubscriber> subscribers = new();

//        private string _ChannelName;
//        public YouTubeChannel(string channelName)
//        {
//            _ChannelName = channelName;
//        }
//        public void NotifySubscriber(string videoTitle)
//        {
//            foreach (var subscriber in subscribers)
//            {
//                subscriber.Update(videoTitle);
//            }
//        }

//        public void Subscribe(ISubscriber subscriber)
//        {
//            subscribers.Add(subscriber);
//            Console.WriteLine("Subscriber added");
//        }

//        public void Unsubscribe(ISubscriber subscriber)
//        {
//            subscribers.Remove(subscriber);
//            Console.WriteLine("Subscriber removed.");
//        }
//        public void UploadVideo(string videoTitle)
//        {
//            Console.WriteLine($"\n{_ChannelName} uploaded a new video: {videoTitle}");
//            NotifySubscriber(videoTitle);
//        }
//    }

//}
