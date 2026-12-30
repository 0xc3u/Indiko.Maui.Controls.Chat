using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Views;
using Android.Widget;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using Indiko.Maui.Controls.Chat.Models;
using Microsoft.Maui.Platform;
using aIO = Java.IO;
using ANet = Android.Net;
using AViews = Android.Views;
using ImageButton = Android.Widget.ImageButton;
using Color = Microsoft.Maui.Graphics.Color;
using Paint = Android.Graphics.Paint;
using Rect = Android.Graphics.Rect;
using RectF = Android.Graphics.RectF;

namespace Indiko.Maui.Controls.Chat.Platforms.Android;

public class ChatMessageAdapter : RecyclerView.Adapter
{
    private readonly Context _context;
    private readonly IList<ChatMessage> _messages;

    public Color OwnMessageBackgroundColor { get; }
    public Color OtherMessageBackgroundColor { get; }
    public Color OwnMessageTextColor { get; }
    public Color OtherMessageTextColor { get; }
    public double MessageFontSize { get; }
    public Color MessageTimeTextColor { get; }
    public double MessageTimeFontSize { get; }
    public string MessageTimeFormat { get; }
    public Color DateTextColor { get; }
    public double DateTextFontSize { get; }
    public Color NewMessagesSeperatorTextColor { get; }
    public double NewMessagesSeperatorFontSize { get; }
    public string NewMessagesSeperatorText { get; }
    public bool ShowNewMessagesSeperator { get; }
    public float AvatarSize { get; }
    public Color AvatarBackgroundColor { get; }
    public Color AvatarTextColor { get; }
    public bool ScrollToFirstNewMessage { get; }
    public Color EmojiReactionTextColor { get; }
    public double EmojiReactionFontSize { get; }
    public ImageSource SendIcon { get; }
    public ImageSource DeliveredIcon { get; }
    public ImageSource ReadIcon { get; }
    public Color ReplyMessageBackgroundColor { get; }
    public Color ReplyMessageTextColor { get; }
    public double ReplyMessageFontSize { get; }
    public Color SystemMessageBackgroundColor { get; }
    public Color SystemMessageTextColor { get; }
    public double SystemMessageFontSize { get; }

    private readonly IMauiContext _mauiContext;
    private readonly ChatView VirtualView;
    private readonly ChatViewHandler _handler;

    public ChatMessageAdapter(Context context, IMauiContext mauiContext, ChatView virtualView, ChatViewHandler handler)
    {
        _context = context;
        _messages = virtualView.Messages;
        _mauiContext = mauiContext;
        _handler = handler;
        VirtualView = virtualView;

        OwnMessageBackgroundColor = VirtualView.OwnMessageBackgroundColor;
        OtherMessageBackgroundColor = VirtualView.OtherMessageBackgroundColor;
        OwnMessageTextColor = VirtualView.OwnMessageTextColor;
        OtherMessageTextColor = VirtualView.OtherMessageTextColor;
        DateTextColor = VirtualView.DateTextColor;
        MessageTimeTextColor = VirtualView.MessageTimeTextColor;
        DateTextFontSize = VirtualView.DateTextFontSize;
        MessageTimeFontSize = VirtualView.MessageTimeFontSize;
        MessageTimeFormat = VirtualView.MessageTimeFormat;
        MessageFontSize = VirtualView.MessageFontSize;
        NewMessagesSeperatorFontSize = VirtualView.NewMessagesSeperatorFontSize;
        NewMessagesSeperatorTextColor = VirtualView.NewMessagesSeperatorTextColor;
        NewMessagesSeperatorText = VirtualView.NewMessagesSeperatorText;
        ScrollToFirstNewMessage = VirtualView.ScrollToFirstNewMessage;
        AvatarSize = VirtualView.AvatarSize;
        AvatarBackgroundColor = VirtualView.AvatarBackgroundColor;
        AvatarTextColor = VirtualView.AvatarTextColor;
        EmojiReactionTextColor = VirtualView.EmojiReactionTextColor;
        EmojiReactionFontSize = VirtualView.EmojiReactionFontSize;
        SendIcon = VirtualView.SendIcon;
        DeliveredIcon = VirtualView.DeliveredIcon;
        ReadIcon = VirtualView.ReadIcon;
        ReplyMessageBackgroundColor = VirtualView.ReplyMessageBackgroundColor;
        ReplyMessageTextColor = VirtualView.ReplyMessageTextColor;
        ReplyMessageFontSize = VirtualView.ReplyMessageFontSize;
        ShowNewMessagesSeperator = VirtualView.ShowNewMessagesSeperator;
        SystemMessageBackgroundColor = VirtualView.SystemMessageBackgroundColor;
        SystemMessageTextColor = VirtualView.SystemMessageTextColor;
        SystemMessageFontSize = VirtualView.SystemMessageFontSize;
    }

    public override int ItemCount => _messages.Count;

    public override RecyclerView.ViewHolder OnCreateViewHolder(ViewGroup parent, int viewType)
    {
        var constraintLayout = new ConstraintLayout(_context)
        {
            LayoutParameters = new ViewGroup.LayoutParams(
                ViewGroup.LayoutParams.MatchParent,
                ViewGroup.LayoutParams.WrapContent)
        };

        // Avatar ImageView

        var avatarSize = PixelExtensions.DpToPx((int)AvatarSize, _context);

        var avatarView = new ImageView(_context)
        {
            Id = AViews.View.GenerateViewId(),
            LayoutParameters = new ConstraintLayout.LayoutParams(avatarSize, avatarSize) // Fixed size
        };
        avatarView.SetScaleType(ImageView.ScaleType.CenterCrop); // Center and crop image
        constraintLayout.AddView(avatarView);

        // Add a circular shape drawable
        var avatarBackground = new GradientDrawable();
        avatarBackground.SetShape(ShapeType.Oval);
        avatarBackground.SetColor(AvatarBackgroundColor.ToPlatform());
        avatarView.Background = avatarBackground;

        // Date TextView
        var dateTextView = new TextView(_context)
        {
            Id = AViews.View.GenerateViewId(),
            TextSize = (float)DateTextFontSize,
            Typeface = Typeface.DefaultBold,
            Visibility = ViewStates.Gone // Initially hidden
        };
        dateTextView.SetTextColor(DateTextColor.ToPlatform());
        dateTextView.SetPadding(32, 16, 32, 16);
        constraintLayout.AddView(dateTextView);

        //New Messages Separator TextView
        var newMessagesSeparatorTextView = new TextView(_context)
        {
            Id = AViews.View.GenerateViewId(),
            Text = NewMessagesSeperatorText,
            TextSize = (float)NewMessagesSeperatorFontSize,
            TextAlignment = AViews.TextAlignment.Center,
            Visibility = ViewStates.Gone // Initially hidden
        };
        newMessagesSeparatorTextView.SetTextColor(NewMessagesSeperatorTextColor.ToPlatform());
        constraintLayout.AddView(newMessagesSeparatorTextView);

        // FrameLayout for message content (Text or Image)
        var frameLayout = new FrameLayout(_context)
        {
            Id = AViews.View.GenerateViewId()
        };
        constraintLayout.AddView(frameLayout);

        // LinearLayout for two rows inside FrameLayout
        var linearLayout = new LinearLayout(_context)
        {
            Orientation = Orientation.Vertical,
            LayoutParameters = new FrameLayout.LayoutParams(
                ViewGroup.LayoutParams.MatchParent,
                ViewGroup.LayoutParams.WrapContent)
        };
        frameLayout.AddView(linearLayout);

        // Sender name (group chats), shown at the top of incoming bubbles for the first of a run.
        var senderNameTextView = new TextView(_context)
        {
            Id = AViews.View.GenerateViewId(),
            TextSize = (float)VirtualView.SenderNameFontSize,
            Typeface = Typeface.DefaultBold,
            Visibility = ViewStates.Gone
        };
        senderNameTextView.SetTextColor(VirtualView.SenderNameTextColor.ToPlatform());
        senderNameTextView.SetPadding(32, 12, 32, 0);
        linearLayout.AddView(senderNameTextView, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.WrapContent));

        // Reply summary container
        var replySummaryFrame = new LinearLayout(_context)
        {
            Id = AViews.View.GenerateViewId(),
            Orientation = Orientation.Vertical,
            Visibility = ViewStates.Gone // Initially hidden
        };
        replySummaryFrame.SetPadding(32, 16, 32, 16); // Padding for the reply summary
        linearLayout.AddView(replySummaryFrame, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.WrapContent));

        // Row 1: Sender name
        var replySenderTextView = new TextView(_context)
        {
            Id = AViews.View.GenerateViewId(),
            TextSize = (float)ReplyMessageFontSize, // Smaller font size for the sender name
            Typeface = Typeface.DefaultBold,
        };
        replySummaryFrame.AddView(replySenderTextView);

        // Row 2: Message preview
        var replyPreviewTextView = new TextView(_context)
        {
            Id = AViews.View.GenerateViewId(),
            TextSize = (float)ReplyMessageFontSize, // Smaller font size for the preview
        };
        replySummaryFrame.AddView(replyPreviewTextView);

        // Message TextView (chat bubble)
        var textView = new TextView(_context)
        {
            Id = AViews.View.GenerateViewId(),
            TextSize = (float)MessageFontSize,
            Visibility = ViewStates.Gone
        };
        textView.SetPadding(32, 16, 32, 16); // Padding inside the bubble
        if (VirtualView.DetectLinks)
        {
            // Make URLs / emails / phone numbers tappable.
            textView.AutoLinkMask = global::Android.Text.Util.MatchOptions.WebUrls | global::Android.Text.Util.MatchOptions.EmailAddresses | global::Android.Text.Util.MatchOptions.PhoneNumbers;
            textView.SetLinkTextColor(VirtualView.LinkTextColor.ToPlatform());
        }
        linearLayout.AddView(textView, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.WrapContent));

        // Link-preview card shown under the text when the message carries a LinkPreview.
        var linkPreviewCard = new LinkPreviewCardView(_context)
        {
            Id = AViews.View.GenerateViewId(),
            Visibility = ViewStates.Gone
        };
        var linkCardParams = new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.WrapContent);
        linkCardParams.SetMargins(24, 8, 24, 16);
        linearLayout.AddView(linkPreviewCard, linkCardParams);

        // Message ImageView (for image messages)
        var imageView = new ImageView(_context)
        {
            Id = AViews.View.GenerateViewId(),
            Visibility = ViewStates.Gone // Initially hidden
        };
        linearLayout.AddView(imageView, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.WrapContent));

        // Inside OnCreateViewHolder, add the VideoView wrapper
        var videoContainer = new FrameLayout(_context)
        {
            Id = AViews.View.GenerateViewId(),
            Visibility = ViewStates.Gone
        };

        // Create the VideoView
        var videoView = new VideoView(_context)
        {
            Id = AViews.View.GenerateViewId()
        };

        // Native media controls (play/pause + seek bar) shown when the user taps the video.
        var mediaController = new MediaController(_context);
        mediaController.SetAnchorView(videoView);
        videoView.SetMediaController(mediaController);

        // Add the VideoView to the container
        videoContainer.AddView(videoView);

        // Poster (first frame, blurred) shown over the VideoView until the user taps play.
        var videoPoster = new ImageView(_context)
        {
            Id = AViews.View.GenerateViewId()
        };
        videoPoster.SetScaleType(ImageView.ScaleType.CenterCrop);
        videoPoster.SetBackgroundColor(global::Android.Graphics.Color.Black);
        videoContainer.AddView(videoPoster, new FrameLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.MatchParent));

        // Central play button overlay.
        var videoPlayButton = new ImageButton(_context)
        {
            Id = AViews.View.GenerateViewId()
        };
        videoPlayButton.SetImageResource(global::Android.Resource.Drawable.IcMediaPlay);
        videoPlayButton.SetColorFilter(global::Android.Graphics.Color.White);
        videoPlayButton.SetBackgroundColor(global::Android.Graphics.Color.Argb(90, 0, 0, 0));
        var playButtonSize = PixelExtensions.DpToPx(56, _context);
        videoContainer.AddView(videoPlayButton, new FrameLayout.LayoutParams(playButtonSize, playButtonSize)
        {
            Gravity = GravityFlags.Center
        });

        linearLayout.AddView(videoContainer, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.WrapContent));

        // Audio (voice-note) row: play/pause, waveform, duration
        var audioContainer = new LinearLayout(_context)
        {
            Id = AViews.View.GenerateViewId(),
            Orientation = Orientation.Horizontal,
            Visibility = ViewStates.Gone
        };
        audioContainer.SetGravity(GravityFlags.CenterVertical);
        audioContainer.SetPadding(24, 16, 24, 16);

        var audioPlayButton = new ImageButton(_context)
        {
            Id = AViews.View.GenerateViewId()
        };
        audioPlayButton.SetBackgroundColor(global::Android.Graphics.Color.Transparent);
        var playSize = PixelExtensions.DpToPx(40, _context);
        audioContainer.AddView(audioPlayButton, new LinearLayout.LayoutParams(playSize, playSize));

        var audioWaveform = new WaveformView(_context)
        {
            Id = AViews.View.GenerateViewId()
        };
        var waveformParams = new LinearLayout.LayoutParams(0, PixelExtensions.DpToPx(32, _context), 1f)
        {
            LeftMargin = PixelExtensions.DpToPx(8, _context)
        };
        audioContainer.AddView(audioWaveform, waveformParams);

        var audioDurationTextView = new TextView(_context)
        {
            Id = AViews.View.GenerateViewId(),
            TextSize = 11f
        };
        audioDurationTextView.SetPadding(PixelExtensions.DpToPx(8, _context), 0, 0, 0);
        audioContainer.AddView(audioDurationTextView, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.WrapContent,
            ViewGroup.LayoutParams.WrapContent));

        linearLayout.AddView(audioContainer, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.WrapContent));

        // Caption shown under image/video media (from the message's TextContent).
        var captionTextView = new TextView(_context)
        {
            Id = AViews.View.GenerateViewId(),
            TextSize = (float)MessageFontSize,
            Visibility = ViewStates.Gone
        };
        captionTextView.SetPadding(32, 8, 32, 16);
        linearLayout.AddView(captionTextView, new LinearLayout.LayoutParams(
            ViewGroup.LayoutParams.MatchParent,
            ViewGroup.LayoutParams.WrapContent));

        // Timestamp TextView (displayed below the message bubble)
        var timestampTextView = new TextView(_context)
        {
            Id = AViews.View.GenerateViewId(),
            TextSize = (float)MessageTimeFontSize
        };
        timestampTextView.SetTextColor(MessageTimeTextColor.ToPlatform());
        constraintLayout.AddView(timestampTextView);

        // Add the reaction container (LinearLayout)
        var reactionContainer = new LinearLayout(_context)
        {
            Id = AViews.View.GenerateViewId(),
            Orientation = Orientation.Horizontal,
            LayoutParameters = new ConstraintLayout.LayoutParams(
                ViewGroup.LayoutParams.WrapContent,
                ViewGroup.LayoutParams.WrapContent)
        };

        // Set margin or padding for the reaction container if needed
        reactionContainer.SetPadding(16, 8, 16, 8);
        constraintLayout.AddView(reactionContainer);

        // Delivery status icon
        var deliveryStatusIcon = new ImageView(_context)
        {
            Id = AViews.View.GenerateViewId(),
            LayoutParameters = new ConstraintLayout.LayoutParams(32, 32) // Set the size of the icon
        };
        constraintLayout.AddView(deliveryStatusIcon);


        // System TextView
        var systemTextView = new TextView(_context)
        {
            Id = AViews.View.GenerateViewId(),
            TextSize = (float)SystemMessageFontSize,
            Visibility = ViewStates.Gone // Initially hidden
        };
        systemTextView.SetTextColor(SystemMessageTextColor.ToPlatform());
        systemTextView.SetPadding(32, 16, 32, 16);

        constraintLayout.AddView(systemTextView);


        // Set up constraints for views
        var constraintSet = new ConstraintSet();
        constraintSet.Clone(constraintLayout);

        // Constraints for DeliveryStatusIcon
        constraintSet.Connect(deliveryStatusIcon.Id, ConstraintSet.Top, timestampTextView.Id, ConstraintSet.Top);
        constraintSet.Connect(deliveryStatusIcon.Id, ConstraintSet.Start, timestampTextView.Id, ConstraintSet.End, 16); // Add spacing

        // Constraints for the reaction container (below the message bubble)
        constraintSet.Connect(reactionContainer.Id, ConstraintSet.Top, frameLayout.Id, ConstraintSet.Bottom, 4);
        constraintSet.Connect(reactionContainer.Id, ConstraintSet.Start, frameLayout.Id, ConstraintSet.Start);
        constraintSet.Connect(reactionContainer.Id, ConstraintSet.End, frameLayout.Id, ConstraintSet.End);

        // Constraints for avatarView
        constraintSet.Connect(avatarView.Id, ConstraintSet.Top, ConstraintSet.ParentId, ConstraintSet.Top, 0);
        constraintSet.Connect(avatarView.Id, ConstraintSet.Start, ConstraintSet.ParentId, ConstraintSet.Start, 32);

        // Constraints for dateTextView
        constraintSet.Connect(dateTextView.Id, ConstraintSet.Top, ConstraintSet.ParentId, ConstraintSet.Top, 16);
        constraintSet.Connect(dateTextView.Id, ConstraintSet.Start, ConstraintSet.ParentId, ConstraintSet.Start, 16);
        constraintSet.Connect(dateTextView.Id, ConstraintSet.End, ConstraintSet.ParentId, ConstraintSet.End, 16);


        // Constraints for systemTextView
        constraintSet.Connect(systemTextView.Id, ConstraintSet.Top, ConstraintSet.ParentId, ConstraintSet.Top, 16);
        constraintSet.Connect(systemTextView.Id, ConstraintSet.Start, ConstraintSet.ParentId, ConstraintSet.Start, 16);
        constraintSet.Connect(systemTextView.Id, ConstraintSet.End, ConstraintSet.ParentId, ConstraintSet.End, 16);


        // Constraints for the "New Messages" separator text
        constraintSet.Connect(newMessagesSeparatorTextView.Id, ConstraintSet.Top, dateTextView.Id, ConstraintSet.Bottom, 8);
        constraintSet.Connect(newMessagesSeparatorTextView.Id, ConstraintSet.Start, ConstraintSet.ParentId, ConstraintSet.Start);
        constraintSet.Connect(newMessagesSeparatorTextView.Id, ConstraintSet.End, ConstraintSet.ParentId, ConstraintSet.End);

        // Constraints for frameLayout (container for textView and imageView)
        constraintSet.Connect(frameLayout.Id, ConstraintSet.Top, newMessagesSeparatorTextView.Id, ConstraintSet.Bottom, 8);
        constraintSet.ConstrainPercentWidth(frameLayout.Id, 0.65f);

        // Constraints for timestampTextView below frameLayout
        constraintSet.Connect(timestampTextView.Id, ConstraintSet.Top, frameLayout.Id, ConstraintSet.Bottom, 4);
        constraintSet.Connect(timestampTextView.Id, ConstraintSet.Start, frameLayout.Id, ConstraintSet.Start);

        constraintSet.ApplyTo(constraintLayout);

        return new ChatMessageViewHolder(constraintLayout, dateTextView, textView, imageView, videoContainer, videoView, timestampTextView, frameLayout,
            newMessagesSeparatorTextView, avatarView, reactionContainer, deliveryStatusIcon, replySummaryFrame, replyPreviewTextView, replySenderTextView, systemTextView,
            audioContainer, audioPlayButton, audioWaveform, audioDurationTextView, videoPoster, videoPlayButton, captionTextView, senderNameTextView, linkPreviewCard);
    }


    public override void OnBindViewHolder(RecyclerView.ViewHolder holder, int position)
    {
        if (holder is ChatMessageViewHolder chatHolder)
        {
            var message = _messages[position];

            chatHolder.DetachEventHandlers(); // Ensure no previous handlers are attached
            chatHolder.AttachEventHandlers(message, VirtualView, _handler);

            // Check if this is the first "New" message in the list
            bool isFirstNewMessage = message.ReadState == MessageReadState.New &&
                                      (position == 0 || _messages[position - 1].ReadState != MessageReadState.New);

            // Display the New Messages Separator and lines only above the first "New" message
            if (isFirstNewMessage && ShowNewMessagesSeperator)
            {
                chatHolder.NewMessagesSeparatorTextView.Visibility = ViewStates.Visible;
                chatHolder.NewMessagesSeparatorTextView.Text = NewMessagesSeperatorText;
            }
            else
            {
                chatHolder.NewMessagesSeparatorTextView.Visibility = ViewStates.Gone;
            }

            // Avatar handling
            if (!message.IsOwnMessage && message.SenderAvatar != null)
            {
                chatHolder.AvatarView.Visibility = ViewStates.Visible;

                // Load avatar as bitmap
                var originalBitmap = BitmapFactory.DecodeByteArray(message.SenderAvatar, 0, message.SenderAvatar.Length);

                // Crop the bitmap into a circular shape
                var circularBitmap = BitmapUtils.CreateCircularBitmap(originalBitmap);

                // Set the circular bitmap to the avatar
                chatHolder.AvatarView.SetImageBitmap(circularBitmap);
            }
            else if (!message.IsOwnMessage)
            {
                chatHolder.AvatarView.Visibility = ViewStates.Visible;

                if (!string.IsNullOrWhiteSpace(message.SenderInitials))
                {
                    var avatarSize = PixelExtensions.DpToPx((int)AvatarSize, _context);
                    // Draw initials in a circular bitmap
                    var initialsBitmap = CreateInitialsBitmap(message.SenderInitials, avatarSize, avatarSize);
                    chatHolder.AvatarView.SetImageBitmap(initialsBitmap);
                }
                else
                {
                    // Default placeholder if initials are not available
                    var avatarPlaceholder = new GradientDrawable();
                    avatarPlaceholder.SetShape(ShapeType.Oval);
                    avatarPlaceholder.SetColor(AvatarBackgroundColor.ToPlatform()); // Placeholder color
                    chatHolder.AvatarView.Background = avatarPlaceholder;
                    chatHolder.AvatarView.SetImageBitmap(null);
                }
            }
            else
            {
                chatHolder.AvatarView.Visibility = ViewStates.Gone;
            }

            bool isSystemMessage = false;
            chatHolder.DateTextView.Visibility = ViewStates.Gone; // group by date set Visibility Gone at first place
            chatHolder.AudioContainer.Visibility = ViewStates.Gone; // hidden unless this is an audio message
            chatHolder.CaptionTextView.Visibility = ViewStates.Gone; // shown only for captioned image/video
            chatHolder.SenderNameTextView.Visibility = ViewStates.Gone; // shown only for first-of-run incoming
            chatHolder.LinkPreviewCard.Visibility = ViewStates.Gone; // shown only for text messages with a LinkPreview

            // Set message type handling
            if (message.MessageType == MessageType.Text)
            {
                chatHolder.ImageView.Visibility = ViewStates.Gone;
                chatHolder.VideoContainer.Visibility = ViewStates.Gone;
                chatHolder.VideoView.Visibility = ViewStates.Gone;
                chatHolder.SystemMessageTextView.Visibility = ViewStates.Gone;
                chatHolder.TextView.Visibility = ViewStates.Visible;
                chatHolder.TextView.Text = message.TextContent;
                chatHolder.TextView.SetTextColor(message.IsOwnMessage ? OwnMessageTextColor.ToPlatform() : OtherMessageTextColor.ToPlatform());

                if (VirtualView.EnableLinkPreview && message.HasLinkPreview)
                {
                    chatHolder.LinkPreviewCard.Configure(message.LinkPreview, VirtualView);
                    chatHolder.LinkPreviewCard.Visibility = ViewStates.Visible;
                }
            }
            else if (message.MessageType == MessageType.Image)
            {
                if (message.BinaryContent != null)
                {
                    chatHolder.TextView.Visibility = ViewStates.Gone;
                    chatHolder.ImageView.Visibility = ViewStates.Visible;
                    chatHolder.VideoContainer.Visibility = ViewStates.Gone;
                    chatHolder.VideoView.Visibility = ViewStates.Gone;
                    chatHolder.SystemMessageTextView.Visibility = ViewStates.Gone;

                    // Decode the bitmap and get its dimensions
                    var bitmap = BitmapFactory.DecodeByteArray(message.BinaryContent, 0, message.BinaryContent.Length);
                    chatHolder.ImageView.SetImageBitmap(bitmap);

                    // Tap the image to open the full-screen zoomable viewer.
                    chatHolder.SetImageViewerData(bitmap, VirtualView.OpenImageFullScreen);

                    SetCaption(chatHolder, message);

                    // Calculate the dimensions for the image bubble
                    var imageDisplayMetrics = _context.Resources.DisplayMetrics;
                    int imagemaxWidth = (int)(imageDisplayMetrics.WidthPixels * 0.65); // Limit width to 65% of screen
                    float aspectRatio = (float)bitmap.Height / bitmap.Width;
                    int adjustedHeight = (int)(imagemaxWidth * aspectRatio);

                    // Set the ImageView's layout parameters to size the bubble to the image
                    chatHolder.ImageView.LayoutParameters = new LinearLayout.LayoutParams(imagemaxWidth, adjustedHeight);

                    chatHolder.ImageView.SetPadding(32, 16, 32, 16);
                }
                else
                {
                    chatHolder.TextView.Visibility = ViewStates.Gone;
                    chatHolder.ImageView.Visibility = ViewStates.Gone;
                    chatHolder.VideoContainer.Visibility = ViewStates.Gone;
                    chatHolder.VideoView.Visibility = ViewStates.Gone;
                    chatHolder.SystemMessageTextView.Visibility = ViewStates.Gone;
                }
            }
            else if (message.MessageType == MessageType.Video)
            {
                if (message.BinaryContent != null)
                {
                    chatHolder.TextView.Visibility = ViewStates.Gone;
                    chatHolder.ImageView.Visibility = ViewStates.Gone;
                    chatHolder.VideoContainer.Visibility = ViewStates.Visible;
                    chatHolder.SystemMessageTextView.Visibility = ViewStates.Gone;

                    // Define the file path based on MessageId
                    var tempFile = new aIO.File(_context.CacheDir, $"{message.MessageId}.mp4");

                    // Check if file exists; if not, create it
                    if (!tempFile.Exists())
                    {
                        using (var fileStream = new FileStream(tempFile.AbsolutePath, FileMode.Create, FileAccess.Write))
                        {
                            fileStream.Write(message.BinaryContent, 0, message.BinaryContent.Length);
                        }
                    }

                    // Set the VideoView source (playback starts only when the user taps play).
                    var videoUri = ANet.Uri.FromFile(tempFile);
                    chatHolder.VideoView.SetVideoURI(videoUri);

                    // Calculate dimensions for the video bubble
                    var videodisplayMetrics = _context.Resources.DisplayMetrics;
                    int videomaxWidth = (int)(videodisplayMetrics.WidthPixels * 0.65);
                    float aspectRatio = 9f / 16f;
                    int adjustedHeight = (int)(videomaxWidth * aspectRatio);

                    // Set layout parameters for the container to size the bubble
                    chatHolder.VideoContainer.LayoutParameters = new LinearLayout.LayoutParams(videomaxWidth, adjustedHeight);

                    // Set padding on the container for consistent styling
                    chatHolder.VideoContainer.SetPadding(32, 16, 32, 16);

                    // Show a blurred first-frame poster + play button; tap to start playback
                    // (full screen by default, or inline when OpenVideoFullScreen is false).
                    chatHolder.SetupVideoPoster(
                        ExtractVideoPoster(tempFile.AbsolutePath),
                        VirtualView.OpenVideoFullScreen,
                        tempFile.AbsolutePath);

                    SetCaption(chatHolder, message);
                }
                else
                {
                    chatHolder.TextView.Visibility = ViewStates.Gone;
                    chatHolder.ImageView.Visibility = ViewStates.Gone;
                    chatHolder.VideoContainer.Visibility = ViewStates.Gone;
                    chatHolder.VideoView.Visibility = ViewStates.Gone;
                }
            }
            else if (message.MessageType == MessageType.Audio)
            {
                chatHolder.TextView.Visibility = ViewStates.Gone;
                chatHolder.ImageView.Visibility = ViewStates.Gone;
                chatHolder.VideoContainer.Visibility = ViewStates.Gone;
                chatHolder.VideoView.Visibility = ViewStates.Gone;
                chatHolder.SystemMessageTextView.Visibility = ViewStates.Gone;
                chatHolder.AudioContainer.Visibility = ViewStates.Visible;

                var audioForeground = (message.IsOwnMessage ? OwnMessageTextColor : OtherMessageTextColor).ToPlatform();
                chatHolder.AudioWaveform.SetColors(
                    WithAlpha(audioForeground, message.IsOwnMessage ? 0.4f : 0.3f),
                    audioForeground);
                chatHolder.AudioWaveform.SetSamples(message.AudioWaveform ?? AudioWaveformHelper.GenerateFallback(message.MessageId));
                chatHolder.AudioDurationTextView.SetTextColor(WithAlpha(audioForeground, 0.85f));

                string audioFile = null;
                if (message.BinaryContent != null)
                {
                    var tempFile = new aIO.File(_context.CacheDir, $"{message.MessageId}.audio");
                    if (!tempFile.Exists())
                    {
                        using var fs = new FileStream(tempFile.AbsolutePath, FileMode.Create, FileAccess.Write);
                        fs.Write(message.BinaryContent, 0, message.BinaryContent.Length);
                    }
                    audioFile = tempFile.AbsolutePath;
                }

                chatHolder.VoicePlayer.Configure(audioFile, message.AudioDuration, audioForeground);
            }
            else if (message.MessageType == MessageType.Date)
            {
                chatHolder.TextView.Visibility = ViewStates.Gone;
                chatHolder.ImageView.Visibility = ViewStates.Gone;
                chatHolder.VideoContainer.Visibility = ViewStates.Gone;
                chatHolder.VideoView.Visibility = ViewStates.Gone;
                chatHolder.AvatarView.Visibility = ViewStates.Gone;
                chatHolder.TimestampTextView.Visibility = ViewStates.Gone;
                chatHolder.NewMessagesSeparatorTextView.Visibility = ViewStates.Gone;

                chatHolder.ReactionContainer.Visibility = ViewStates.Gone;
                chatHolder.DeliveryStatusIcon.Visibility = ViewStates.Gone;
                chatHolder.SystemMessageTextView.Visibility = ViewStates.Gone;
                chatHolder.ReplySummaryFrame.Visibility = ViewStates.Gone;
                chatHolder.ReplySenderTextView.Visibility = ViewStates.Gone;
                chatHolder.ReplyPreviewTextView.Visibility = ViewStates.Gone;

                if (message.Timestamp.Year == 1)
                {
                    chatHolder.DateTextView.Visibility = ViewStates.Gone;
                    chatHolder.DateTextView.Text = string.Empty;
                }
                else
                {
                    chatHolder.DateTextView.Visibility = ViewStates.Visible;
                    chatHolder.DateTextView.Text = message.TextContent;
                }
            }
            else if (message.MessageType == MessageType.System)
            {
                chatHolder.TextView.Visibility = ViewStates.Gone;
                chatHolder.ImageView.Visibility = ViewStates.Gone;
                chatHolder.VideoContainer.Visibility = ViewStates.Gone;
                chatHolder.VideoView.Visibility = ViewStates.Gone;
                chatHolder.AvatarView.Visibility = ViewStates.Gone;
                chatHolder.TimestampTextView.Visibility = ViewStates.Gone;
                chatHolder.ReactionContainer.Visibility = ViewStates.Gone;
                chatHolder.ReplySummaryFrame.Visibility = ViewStates.Gone;
                chatHolder.DeliveryStatusIcon.Visibility = ViewStates.Gone;
                chatHolder.NewMessagesSeparatorTextView.Visibility = ViewStates.Gone;

                chatHolder.DateTextView.Visibility = ViewStates.Gone;
                chatHolder.DateTextView.Text = string.Empty;

                chatHolder.SystemMessageTextView.Text = message.TextContent;
                chatHolder.SystemMessageTextView.SetTextColor(SystemMessageTextColor.ToPlatform());
                chatHolder.SystemMessageTextView.TextSize = (float)SystemMessageFontSize;

                var systemMessageBackgroundDrawable = new GradientDrawable();
                systemMessageBackgroundDrawable.SetShape(ShapeType.Rectangle);
                systemMessageBackgroundDrawable.SetColor(SystemMessageBackgroundColor.ToPlatform());
                systemMessageBackgroundDrawable.SetCornerRadius(24f); // Larger radius for a rounded rectangle
                chatHolder.SystemMessageTextView.Background = systemMessageBackgroundDrawable;

                chatHolder.SystemMessageTextView.Visibility = ViewStates.Visible;
                isSystemMessage = true;
            }

            if (!isSystemMessage)
            {
                if (message.Reactions != null && message.Reactions.Any())
                {
                    chatHolder.ReactionContainer.Visibility = ViewStates.Visible;
                    chatHolder.ReactionContainer.RemoveAllViews(); // Ensure no old reactions persist

                    foreach (var reaction in message.Reactions)
                    {
                        var reactionTextView = new TextView(_context)
                        {
                            Text = $"{reaction.Emoji} {reaction.Count}",
                            TextSize = (float)EmojiReactionFontSize
                        };
                        reactionTextView.SetTextColor(EmojiReactionTextColor.ToPlatform());

                        var layoutParams = new LinearLayout.LayoutParams(
                            ViewGroup.LayoutParams.WrapContent,
                            ViewGroup.LayoutParams.WrapContent)
                        {
                            LeftMargin = 8
                        };

                        reactionTextView.LayoutParameters = layoutParams;
                        chatHolder.ReactionContainer.AddView(reactionTextView);
                    }
                }
                else
                {
                    chatHolder.ReactionContainer.Visibility = ViewStates.Gone; // Hide if no reactions exist
                }

                if (message.DeliveryState == MessageDeliveryState.Sent && SendIcon != null)
                {
                    SetImageSourceToImageView(SendIcon, chatHolder.DeliveryStatusIcon);
                }
                else if (message.DeliveryState == MessageDeliveryState.Delivered && DeliveredIcon != null)
                {
                    SetImageSourceToImageView(DeliveredIcon, chatHolder.DeliveryStatusIcon);
                }
                else if (message.DeliveryState == MessageDeliveryState.Read && ReadIcon != null)
                {
                    SetImageSourceToImageView(ReadIcon, chatHolder.DeliveryStatusIcon);
                }

                // Set dynamic width for the message bubble (65% of screen width)
                var displayMetrics = _context.Resources.DisplayMetrics;
                int maxWidth = (int)(displayMetrics.WidthPixels * 0.65);
                chatHolder.FrameLayout.LayoutParameters.Width = maxWidth;

                var frameLayoutBackgroundDrawable = new GradientDrawable();
                frameLayoutBackgroundDrawable.SetColor(message.IsOwnMessage ? OwnMessageBackgroundColor.ToPlatform() : OtherMessageBackgroundColor.ToPlatform());
                frameLayoutBackgroundDrawable.SetCornerRadius(24f);
                chatHolder.FrameLayout.Background = frameLayoutBackgroundDrawable;

                // Reset Reply Summary visibility & text
                chatHolder.ReplySummaryFrame.Visibility = ViewStates.Gone;
                chatHolder.ReplySenderTextView.Visibility = ViewStates.Gone;
                chatHolder.ReplyPreviewTextView.Visibility = ViewStates.Gone;


                chatHolder.ReplySenderTextView.Text = string.Empty;
                chatHolder.ReplyPreviewTextView.Text = string.Empty;

                if (message.IsRepliedMessage && message.ReplyToMessage != null)
                {
                    // Set sender name and preview
                    chatHolder.ReplySenderTextView.Text = message.ReplyToMessage.SenderId;
                    chatHolder.ReplySenderTextView.SetTextColor(ReplyMessageTextColor.ToPlatform());

                    chatHolder.ReplyPreviewTextView.Text = RepliedMessage.GenerateTextPreview(message.ReplyToMessage.TextPreview);
                    chatHolder.ReplyPreviewTextView.SetTextColor(ReplyMessageTextColor.ToPlatform());

                    var replyBackground = new GradientDrawable();
                    replyBackground.SetColor(ReplyMessageBackgroundColor.ToPlatform());
                    replyBackground.SetCornerRadius(24f);
                    chatHolder.ReplySummaryFrame.Background = replyBackground;

                    chatHolder.ReplySummaryFrame.Visibility = ViewStates.Visible;
                    chatHolder.ReplySenderTextView.Visibility = ViewStates.Visible;
                    chatHolder.ReplyPreviewTextView.Visibility = ViewStates.Visible;
                }

                chatHolder.DeliveryStatusIcon.Visibility = (message.MessageType == MessageType.Date || message.MessageType == MessageType.System) ? ViewStates.Gone : ViewStates.Visible;
                chatHolder.TimestampTextView.Visibility = (message.MessageType == MessageType.Date || message.MessageType == MessageType.System) ? ViewStates.Gone : ViewStates.Visible;
                chatHolder.TimestampTextView.Text = message.Timestamp.ToString(MessageTimeFormat);

                // Sender name (group chats): first message of a sender run on incoming bubbles.
                var showSenderName = VirtualView.ShowSenderName
                    && !message.IsOwnMessage
                    && !string.IsNullOrEmpty(message.SenderName)
                    && MessageGrouping.IsFirstOfSenderRun(_messages, position);
                if (showSenderName)
                {
                    chatHolder.SenderNameTextView.Text = message.SenderName;
                    chatHolder.SenderNameTextView.Visibility = ViewStates.Visible;
                }
                else
                {
                    chatHolder.SenderNameTextView.Visibility = ViewStates.Gone;
                }
            }

            var constraintSet = new ConstraintSet();
            constraintSet.Clone((ConstraintLayout)holder.ItemView);

            if (!isSystemMessage)
            {
                if (message.IsOwnMessage)
                {
                    constraintSet.Clear(chatHolder.AvatarView.Id, ConstraintSet.Start);
                    constraintSet.Clear(chatHolder.FrameLayout.Id, ConstraintSet.Start);
                    constraintSet.Connect(chatHolder.FrameLayout.Id, ConstraintSet.End, ConstraintSet.ParentId, ConstraintSet.End, 16);

                    constraintSet.Clear(chatHolder.TimestampTextView.Id, ConstraintSet.Start);
                    constraintSet.Connect(chatHolder.TimestampTextView.Id, ConstraintSet.End, chatHolder.FrameLayout.Id, ConstraintSet.End);


                    constraintSet.Clear(chatHolder.DeliveryStatusIcon.Id, ConstraintSet.Start);
                    constraintSet.Connect(chatHolder.DeliveryStatusIcon.Id, ConstraintSet.End, chatHolder.TimestampTextView.Id, ConstraintSet.Start, 16); // Add spacing
                }
                else
                {
                    constraintSet.Connect(chatHolder.AvatarView.Id, ConstraintSet.Start, ConstraintSet.ParentId, ConstraintSet.Start, 16);
                    constraintSet.Connect(chatHolder.AvatarView.Id, ConstraintSet.Top, chatHolder.FrameLayout.Id, ConstraintSet.Top);

                    constraintSet.Clear(chatHolder.FrameLayout.Id, ConstraintSet.End);
                    constraintSet.Connect(chatHolder.FrameLayout.Id, ConstraintSet.Start, chatHolder.AvatarView.Id, ConstraintSet.End, 28);

                    constraintSet.Clear(chatHolder.TimestampTextView.Id, ConstraintSet.End);
                    constraintSet.Connect(chatHolder.TimestampTextView.Id, ConstraintSet.Start, chatHolder.FrameLayout.Id, ConstraintSet.Start);

                    constraintSet.Clear(chatHolder.DeliveryStatusIcon.Id, ConstraintSet.End);
                    constraintSet.Connect(chatHolder.DeliveryStatusIcon.Id, ConstraintSet.Start, chatHolder.TimestampTextView.Id, ConstraintSet.End, 16); // Add spacing
                }

                // Align the ReactionContainer based on IsOwnMessage
                if (message.IsOwnMessage)
                {
                    // Align ReactionContainer to the left of the chat bubble
                    constraintSet.Clear(chatHolder.ReactionContainer.Id, ConstraintSet.End);
                    constraintSet.Connect(chatHolder.ReactionContainer.Id, ConstraintSet.Start, chatHolder.FrameLayout.Id, ConstraintSet.Start);
                }
                else
                {
                    // Align ReactionContainer to the right of the chat bubble
                    constraintSet.Clear(chatHolder.ReactionContainer.Id, ConstraintSet.Start);
                    constraintSet.Connect(chatHolder.ReactionContainer.Id, ConstraintSet.End, chatHolder.FrameLayout.Id, ConstraintSet.End);
                }
            }

            constraintSet.ApplyTo((ConstraintLayout)holder.ItemView);
        }
    }


    private static global::Android.Graphics.Color WithAlpha(global::Android.Graphics.Color color, float alpha)
        => global::Android.Graphics.Color.Argb((int)(alpha * 255), color.R, color.G, color.B);

    private void SetCaption(ChatMessageViewHolder holder, ChatMessage message)
    {
        if (!string.IsNullOrEmpty(message.TextContent))
        {
            holder.CaptionTextView.Text = message.TextContent;
            holder.CaptionTextView.SetTextColor((message.IsOwnMessage ? OwnMessageTextColor : OtherMessageTextColor).ToPlatform());
            holder.CaptionTextView.Visibility = ViewStates.Visible;
        }
        else
        {
            holder.CaptionTextView.Visibility = ViewStates.Gone;
        }
    }

    private static global::Android.Graphics.Bitmap ExtractVideoPoster(string filePath)
    {
        try
        {
            using var retriever = new global::Android.Media.MediaMetadataRetriever();
            retriever.SetDataSource(filePath);
            return retriever.GetFrameAtTime(0); // first frame
        }
        catch
        {
            return null; // no poster — the dark scrim + play button still indicate a video
        }
    }

    private void SetImageSourceToImageView(ImageSource imageSource, ImageView imageView)
    {
        if (imageSource == null || imageView == null || _mauiContext == null)
            return;

        try
        {
            ImageSourceExtensions.LoadImage(imageSource, _mauiContext, (img) =>
            {
                if (img.Value != null)
                {
                    imageView.SetImageDrawable(img.Value);
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error resolving ImageSource: {ex.Message}");
        }
    }

    public Bitmap CreateInitialsBitmap(string initials, int width, int height)
    {
        Bitmap output = Bitmap.CreateBitmap(width, height, Bitmap.Config.Argb8888);

        using (Canvas canvas = new Canvas(output))
        {
            // Draw the circular background
            Paint backgroundPaint = new Paint
            {
                AntiAlias = true,
                Color = AvatarBackgroundColor.ToPlatform() // Background color
            };
            canvas.DrawCircle(width / 2f, height / 2f, width / 2f, backgroundPaint);

            // Draw the initials
            Paint textPaint = new Paint
            {
                AntiAlias = true,
                Color = AvatarTextColor.ToPlatform(), // Text color
                TextAlign = Paint.Align.Center,
                TextSize = width / 3f // Adjust text size based on avatar size
            };

            // Calculate text position
            Rect textBounds = new Rect();
            textPaint.GetTextBounds(initials, 0, initials.Length, textBounds);
            float x = width / 2f;
            float y = (height / 2f) - textBounds.ExactCenterY();

            // Draw the text
            canvas.DrawText(initials, x, y, textPaint);
        }

        return output;
    }
}