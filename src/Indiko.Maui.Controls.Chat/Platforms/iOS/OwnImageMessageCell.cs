using CoreGraphics;
using Foundation;
using Indiko.Maui.Controls.Chat.Models;
using Microsoft.Maui.Platform;
using UIKit;

namespace Indiko.Maui.Controls.Chat.Platforms.iOS;

internal class OwnImageMessageCell : UICollectionViewCell
{
    public static readonly NSString Key = new(nameof(OwnImageMessageCell));
    private ChatView _chatView;
    private ChatMessage _message;

    private UIImageView _imageView;

    private UIView _bubbleView;
    private UILabel _timeLabel;
    private UIStackView _reactionsStackView;
    private UIImageView _deliveryStateImageView;

    private UIView _replyView;
    private UILabel _replyPreviewTextLabel;
    private UILabel _replySenderTextLabel;
    private NSLayoutConstraint _messageImagelTopConstraint;
    private NSLayoutConstraint _imageAspectConstraint;
    private UILongPressGestureRecognizer _longPressGesture;

    private UILabel _captionLabel;
    private NSLayoutConstraint _imageBottomToBubble;
    private NSLayoutConstraint _imageBottomToCaption;
    private NSLayoutConstraint _captionBottomToBubble;

    // Cap the displayed image height so a tall photo can't blow up the bubble.
    private const float MaxImageHeight = 280f;


    public OwnImageMessageCell(ObjCRuntime.NativeHandle handle) : base(handle)
    {
        SetupLayout();
    }

    public override UICollectionViewLayoutAttributes PreferredLayoutAttributesFittingAttributes(UICollectionViewLayoutAttributes layoutAttributes)
    {
        return CellSizingHelper.CalculateFittingAttributes(layoutAttributes, ContentView, _message?.MessageId);
    }


    private void SetupLayout()
    {
        // Chat bubble setup
        _bubbleView = new UIView
        {
            TranslatesAutoresizingMaskIntoConstraints = false,
            BackgroundColor = UIColor.FromRGBA(113 / 255.0f, 0 / 255.0f, 223 / 255.0f, 1.0f),
            ClipsToBounds = true
        };
        _bubbleView.Layer.CornerRadius = 16;

        // Chat reply view setup
        _replyView = new UIView
        {
            TranslatesAutoresizingMaskIntoConstraints = false,
            BackgroundColor = UIColor.FromRGBA(230 / 255.0f, 223 / 255.0f, 255 / 255.0f, 1.0f),
            ClipsToBounds = true
        };
        _replyView.Layer.CornerRadius = 4;
        _replyPreviewTextLabel = new UILabel
        {
            Lines = 0,
            LineBreakMode = UILineBreakMode.WordWrap,
            TranslatesAutoresizingMaskIntoConstraints = false,
            TextAlignment = UITextAlignment.Left,
            TextColor = UIColor.Black
        };

        _replySenderTextLabel = new UILabel
        {
            Lines = 1,
            LineBreakMode = UILineBreakMode.TailTruncation,
            TranslatesAutoresizingMaskIntoConstraints = false,
            TextAlignment = UITextAlignment.Left,
            TextColor = UIColor.Black
        };


        // Message Image
        _imageView = new UIImageView
        {
            TranslatesAutoresizingMaskIntoConstraints = false,
            ContentMode = UIViewContentMode.ScaleAspectFit,
            ClipsToBounds = true
        };
        // The image's intrinsic (raw pixel) size must not drive the bubble height —
        // a per-image aspect-ratio constraint and the max-height cap do that instead.
        _imageView.SetContentCompressionResistancePriority((float)UILayoutPriority.DefaultLow, UILayoutConstraintAxis.Vertical);
        _imageView.SetContentHuggingPriority((float)UILayoutPriority.DefaultLow, UILayoutConstraintAxis.Vertical);

        // Message timestamp
        _timeLabel = new UILabel
        {
            Font = UIFont.SystemFontOfSize(12),
            TextColor = UIColor.LightGray,
            TranslatesAutoresizingMaskIntoConstraints = false,
            TextAlignment = UITextAlignment.Right
        };

        // Message reaction stack (horizontal Emoji-List)
        _reactionsStackView = new UIStackView
        {
            Axis = UILayoutConstraintAxis.Horizontal,
            Distribution = UIStackViewDistribution.Fill,
            Alignment = UIStackViewAlignment.Center,
            Spacing = 8,
            TranslatesAutoresizingMaskIntoConstraints = false
        };

        // delivery state setup
        _deliveryStateImageView = new UIImageView
        {
            TranslatesAutoresizingMaskIntoConstraints = false,
            ContentMode = UIViewContentMode.ScaleAspectFit,
            ClipsToBounds = true
        };

        // Optional caption shown under the image (from the message's TextContent).
        _captionLabel = new UILabel
        {
            Lines = 0,
            LineBreakMode = UILineBreakMode.WordWrap,
            TranslatesAutoresizingMaskIntoConstraints = false,
            TextAlignment = UITextAlignment.Left
        };

        // add child views into hierarchical order
        ContentView.AddSubviews(_bubbleView, _imageView, _captionLabel, _replyView, _replySenderTextLabel, _replyPreviewTextLabel, _timeLabel, _deliveryStateImageView, _reactionsStackView);

        // Layout-Constraints
        NSLayoutConstraint.ActivateConstraints(new[]
        {
            // Chat bubble
            _bubbleView.TrailingAnchor.ConstraintEqualTo(ContentView.TrailingAnchor, -10),
            _bubbleView.LeadingAnchor.ConstraintGreaterThanOrEqualTo(ContentView.LeadingAnchor, 50),
            _bubbleView.TopAnchor.ConstraintEqualTo(ContentView.TopAnchor, 10),
            _bubbleView.BottomAnchor.ConstraintEqualTo(_reactionsStackView.TopAnchor, -4),

             // Message reply view inside chat bubble
            _replyView.TopAnchor.ConstraintEqualTo(_bubbleView.TopAnchor, 10),
            _replyView.LeadingAnchor.ConstraintEqualTo(_bubbleView.LeadingAnchor, 10),
            _replyView.TrailingAnchor.ConstraintEqualTo(_bubbleView.TrailingAnchor, -10),
                        
            // Reply sender text inside reply view
            _replySenderTextLabel.TopAnchor.ConstraintEqualTo(_replyView.TopAnchor, 10),
            _replySenderTextLabel.LeadingAnchor.ConstraintEqualTo(_replyView.LeadingAnchor, 10),
            _replySenderTextLabel.TrailingAnchor.ConstraintEqualTo(_replyView.TrailingAnchor, -10),

            // Reply preview text inside reply view
            _replyPreviewTextLabel.TopAnchor.ConstraintEqualTo(_replySenderTextLabel.BottomAnchor, 4),
            _replyPreviewTextLabel.LeadingAnchor.ConstraintEqualTo(_replyView.LeadingAnchor, 10),
            _replyPreviewTextLabel.TrailingAnchor.ConstraintEqualTo(_replyView.TrailingAnchor, -10),
            _replyPreviewTextLabel.BottomAnchor.ConstraintEqualTo(_replyView.BottomAnchor, -10),

            // Message Image inside chat bubble (bottom managed dynamically for the caption)
            _messageImagelTopConstraint = _imageView.TopAnchor.ConstraintEqualTo(_replyView.BottomAnchor, 10),
            _imageView.LeadingAnchor.ConstraintEqualTo(_bubbleView.LeadingAnchor, 10),
            _imageView.TrailingAnchor.ConstraintEqualTo(_bubbleView.TrailingAnchor, -10),
            _imageView.HeightAnchor.ConstraintLessThanOrEqualTo(MaxImageHeight),

            // Caption under the image
            _captionLabel.LeadingAnchor.ConstraintEqualTo(_bubbleView.LeadingAnchor, 10),
            _captionLabel.TrailingAnchor.ConstraintEqualTo(_bubbleView.TrailingAnchor, -10),


            // Message Emoji-reactions
            _reactionsStackView.TopAnchor.ConstraintEqualTo(_bubbleView.BottomAnchor, 4),
            _reactionsStackView.LeadingAnchor.ConstraintEqualTo(_bubbleView.LeadingAnchor),
            _reactionsStackView.TrailingAnchor.ConstraintLessThanOrEqualTo(_bubbleView.TrailingAnchor),
            _reactionsStackView.WidthAnchor.ConstraintLessThanOrEqualTo(_bubbleView.WidthAnchor, 0.5f), // limit width to 50% of the chat bubble width

            // Message time stamp
            _timeLabel.TopAnchor.ConstraintEqualTo(_reactionsStackView.TopAnchor, 4),
            _timeLabel.TrailingAnchor.ConstraintEqualTo(_deliveryStateImageView.LeadingAnchor, -4),
            _timeLabel.LeadingAnchor.ConstraintEqualTo(_bubbleView.LeadingAnchor),
            _timeLabel.BottomAnchor.ConstraintEqualTo(ContentView.BottomAnchor, -10),

            // Delivery state icon
            _deliveryStateImageView.CenterYAnchor.ConstraintEqualTo(_timeLabel.CenterYAnchor),
            _deliveryStateImageView.TrailingAnchor.ConstraintEqualTo(_bubbleView.TrailingAnchor),
            _deliveryStateImageView.WidthAnchor.ConstraintEqualTo(16),
            _deliveryStateImageView.HeightAnchor.ConstraintEqualTo(16)

        });
        
        // Image bottom is pinned either to the bubble (no caption) or to the caption (with caption).
        _imageBottomToBubble = _imageView.BottomAnchor.ConstraintEqualTo(_bubbleView.BottomAnchor, -10);
        _imageBottomToCaption = _imageView.BottomAnchor.ConstraintEqualTo(_captionLabel.TopAnchor, -8);
        _captionBottomToBubble = _captionLabel.BottomAnchor.ConstraintEqualTo(_bubbleView.BottomAnchor, -10);
        _imageBottomToBubble.Active = true;

        // Initialize long press gesture
        _longPressGesture = new UILongPressGestureRecognizer(LongPressHandler);
        _bubbleView.AddGestureRecognizer(_longPressGesture);

        // Tap the reply preview to jump to the original message.
        _replyView.UserInteractionEnabled = true;
        _replyView.AddGestureRecognizer(new UITapGestureRecognizer(() =>
        {
            if (_message?.ReplyToMessage == null)
                return;
            _replyView.AnimateFade();
            _chatView?.NotifyRepliedMessageTapped(_message.ReplyToMessage.MessageId);
        }));

        // Tap the image to open the full-screen zoomable viewer.
        _imageView.UserInteractionEnabled = true;
        _imageView.AddGestureRecognizer(new UITapGestureRecognizer(OnImageTapped));

        ContentView.Transform = CoreGraphics.CGAffineTransform.MakeScale(1, -1);
    }

    private void OnImageTapped()
    {
        if (_chatView?.OpenImageFullScreen == true && _imageView.Image != null)
        {
            ImageViewerController.Present(_imageView.Image);
        }
    }

    public void Update(int index, ChatMessage message, ChatView chatView, IMauiContext mauiContext)
    {
        if (chatView == null || message == null || mauiContext == null)
        {
            return;
        }

        _chatView = chatView;
        _message = message;

        try
        {
            _bubbleView.AddWeakTapGestureRecognizerWithCommand(_message, _chatView.MessageTappedCommand);
            _bubbleView.UserInteractionEnabled = true;

            _reactionsStackView.AddWeakTapGestureRecognizerWithCommand(_message, _chatView.EmojiReactionTappedCommand);
            _reactionsStackView.UserInteractionEnabled = true;


            // set width to 65% of the _bubbleView
            // var width = UIScreen.MainScreen.Bounds.Width * 0.65f;
            // _bubbleView.WidthAnchor.ConstraintGreaterThanOrEqualTo(width).Active = true;

            if (message.BinaryContent != null)
            {
                var tempFile = Path.Combine(FileSystem.Current.CacheDirectory, $"{message.MessageId}.png");

                if (!File.Exists(tempFile))
                {
                    File.WriteAllBytes(tempFile, message.BinaryContent);
                }

                var image = UIImage.FromFile(tempFile);
                _imageView.Image = image;
                _imageView.Hidden = false;
                ApplyImageAspect(image);
            }
            else
            {
                _imageView.Image = null;
                _imageView.Hidden = true;
                ApplyImageAspect(null);
            }

            // Optional caption under the image (from TextContent).
            if (!string.IsNullOrEmpty(message.TextContent))
            {
                _captionLabel.Hidden = false;
                _captionLabel.Text = message.TextContent;
                _captionLabel.TextColor = chatView.OwnMessageTextColor.ToPlatform();
                _captionLabel.Font = UIFont.SystemFontOfSize((nfloat)chatView.MessageFontSize);

                _imageBottomToBubble.Active = false;
                _imageBottomToCaption.Active = true;
                _captionBottomToBubble.Active = true;
            }
            else
            {
                _captionLabel.Hidden = true;
                _captionLabel.Text = null;
                _imageBottomToCaption.Active = false;
                _captionBottomToBubble.Active = false;
                _imageBottomToBubble.Active = true;
            }

            if (message.IsRepliedMessage && message.ReplyToMessage != null)
            {
                _replyView.BackgroundColor = chatView.ReplyMessageBackgroundColor.ToPlatform();

                _replyPreviewTextLabel.Text = RepliedMessage.GenerateTextPreview(message.ReplyToMessage.TextPreview);
                _replyPreviewTextLabel.TextColor = chatView.ReplyMessageTextColor.ToPlatform();
                _replyPreviewTextLabel.Font = UIFont.SystemFontOfSize((nfloat)chatView.ReplyMessageFontSize);

                _replySenderTextLabel.Text = RepliedMessage.GenerateTextPreview(message.ReplyToMessage.SenderId);
                _replySenderTextLabel.TextColor = chatView.ReplyMessageTextColor.ToPlatform();
                _replySenderTextLabel.Font = UIFont.SystemFontOfSize((nfloat)chatView.ReplyMessageFontSize);

                _replyView.Hidden = false;
                _replySenderTextLabel.Hidden = false;
                _replyPreviewTextLabel.Hidden = false;

                // Update the top constraint of the message label
                _messageImagelTopConstraint.Active = false;
                _messageImagelTopConstraint = _imageView.TopAnchor.ConstraintEqualTo(_replyView.BottomAnchor, 10);
                _messageImagelTopConstraint.Active = true;
            }
            else
            {
                _replyView.Hidden = true;
                _replySenderTextLabel.Hidden = true;
                _replyPreviewTextLabel.Hidden = true;

                // Update the top constraint of the message label
                _messageImagelTopConstraint.Active = false;
                _messageImagelTopConstraint = _imageView.TopAnchor.ConstraintEqualTo(_bubbleView.TopAnchor, 10);
                _messageImagelTopConstraint.Active = true;
            }

            _timeLabel.Font = UIFont.SystemFontOfSize((nfloat)chatView.MessageTimeFontSize);
            _timeLabel.TextColor = chatView.MessageTimeTextColor.ToPlatform();
            _timeLabel.Text = message.Timestamp.ToString(chatView.MessageTimeFormat);

            _bubbleView.BackgroundColor = chatView.OwnMessageBackgroundColor.ToPlatform();

            _reactionsStackView.UpdateReactions(message.Reactions, chatView);

            // Delivery state
            _deliveryStateImageView.Image = null;
            _deliveryStateImageView.Hidden = true;

            switch (message.DeliveryState)
            {
                case MessageDeliveryState.Sent:
                    if (chatView.SendIcon != null)
                    {
                        _deliveryStateImageView.Image = UIImageExtensions.GetImageFromImageSource(mauiContext, chatView.SendIcon);
                    }
                    break;
                case MessageDeliveryState.Delivered:
                    if (chatView.DeliveredIcon != null)
                    {
                        _deliveryStateImageView.Image = UIImageExtensions.GetImageFromImageSource(mauiContext, chatView.DeliveredIcon);
                    }
                    break;
                case MessageDeliveryState.Read:
                    if (chatView.ReadIcon != null)
                    {
                        _deliveryStateImageView.Image = UIImageExtensions.GetImageFromImageSource(mauiContext, chatView.ReadIcon);
                    }
                    break;
                default:
                    break;
            }

            if (_deliveryStateImageView.Image != null)
            {
                _deliveryStateImageView.Hidden = false;
            }

            // Force layout refresh
            SetNeedsLayout();
            LayoutIfNeeded();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in {nameof(OwnImageMessageCell)}.{nameof(Update)}: {ex.Message}");
        }
    }
    
    // Pins the image view's height to its width by the image's aspect ratio so the bubble
    // sizes to the picture instead of the raw pixel dimensions. Priority is just below the
    // required max-height cap, so very tall images letterbox within the cap rather than conflict.
    private void ApplyImageAspect(UIImage image)
    {
        if (_imageAspectConstraint != null)
        {
            _imageAspectConstraint.Active = false;
            _imageAspectConstraint = null;
        }

        if (image == null || image.Size.Width <= 0 || image.Size.Height <= 0)
        {
            return;
        }

        var ratio = (nfloat)(image.Size.Height / image.Size.Width);
        _imageAspectConstraint = _imageView.HeightAnchor.ConstraintEqualTo(_imageView.WidthAnchor, multiplier: ratio);
        _imageAspectConstraint.Priority = (float)UILayoutPriority.Required - 1;
        _imageAspectConstraint.Active = true;
    }

    private void LongPressHandler(UILongPressGestureRecognizer recognizer)
    {
        if (recognizer.State == UIGestureRecognizerState.Began)
        {
            var contextMenu = new ChatContextMenuView(_chatView, _message, _bubbleView, DismissContextMenu);
            contextMenu.Show();
        }
    }

    private void DismissContextMenu()
    {
        Console.WriteLine("Context menu dismissed");
    }
}