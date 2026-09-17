using CoreGraphics;
using Foundation;
using Indiko.Maui.Controls.Chat.Models;
using Microsoft.Maui.Platform;
using UIKit;

namespace Indiko.Maui.Controls.Chat.Platforms.iOS;

internal class OtherTextMessageCell : UICollectionViewCell
{
    public static readonly NSString Key = new(nameof(OtherTextMessageCell));
    private ChatView _chatView;
    private ChatMessage _message;

    private LinkTextView _messageLabel;
    private UIImageView _avatarImageView;
    private UIView _bubbleView;
    private UILabel _timeLabel;
    private UIStackView _reactionsStackView;
    private UIImageView _deliveryStateImageView;

    private UIView _replyView;
    private UILabel _replyPreviewTextLabel;
    private UILabel _replySenderTextLabel;

    private NSLayoutConstraint _messageLabelTopConstraint;
    private UILongPressGestureRecognizer _longPressGesture;

    private UILabel _senderNameLabel;
    private NSLayoutConstraint _replyTopConstraint;

    private LinkPreviewCardView _linkCard;
    private NSLayoutConstraint _messageBottomToBubble;
    private NSLayoutConstraint _messageBottomToCard;
    private NSLayoutConstraint _cardBottomToBubble;


    public OtherTextMessageCell(ObjCRuntime.NativeHandle handle) : base(handle)
    {
        SetupLayout();
    }

    public override UICollectionViewLayoutAttributes PreferredLayoutAttributesFittingAttributes(UICollectionViewLayoutAttributes layoutAttributes)
    {
        return CellSizingHelper.CalculateFittingAttributes(layoutAttributes, ContentView, _message?.MessageId);
    }

    private void SetupLayout()
    {
        // Avatar setup
        _avatarImageView = new UIImageView
        {
            TranslatesAutoresizingMaskIntoConstraints = false,
            ContentMode = UIViewContentMode.ScaleAspectFill,
            ClipsToBounds = true
        };
        _avatarImageView.Layer.CornerRadius = 20;

        // Chat bubble setup
        _bubbleView = new UIView
        {
            TranslatesAutoresizingMaskIntoConstraints = false,
            BackgroundColor = UIColor.Clear,
            ClipsToBounds = true
        };
        _bubbleView.Layer.CornerRadius = 16;

        // Message text
        _messageLabel = new LinkTextView
        {
            TranslatesAutoresizingMaskIntoConstraints = false,
            TextAlignment = UITextAlignment.Left
        };

        // Chat reply view setup
        _replyView = new UIView
        {
            TranslatesAutoresizingMaskIntoConstraints = false,
            BackgroundColor = UIColor.Clear,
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

        // Message timestamp
        _timeLabel = new UILabel
        {
            Font = UIFont.SystemFontOfSize(12),
            TextColor = UIColor.LightGray,
            TranslatesAutoresizingMaskIntoConstraints = false,
            TextAlignment = UITextAlignment.Left 
        };

        _messageLabel.SetContentCompressionResistancePriority((float)UILayoutPriority.Required, UILayoutConstraintAxis.Vertical);
        _timeLabel.SetContentHuggingPriority((float)UILayoutPriority.DefaultLow, UILayoutConstraintAxis.Horizontal);

        // Message reaction stack (horizontal Emoji-List)
        _reactionsStackView = new UIStackView
        {
            Axis = UILayoutConstraintAxis.Horizontal,
            Distribution = UIStackViewDistribution.Fill,
            Alignment = UIStackViewAlignment.Center,
            Spacing = 8,
            TranslatesAutoresizingMaskIntoConstraints = false,
        };

        // delivery state setup
        _deliveryStateImageView = new UIImageView
        {
            TranslatesAutoresizingMaskIntoConstraints = false,
            ContentMode = UIViewContentMode.ScaleAspectFit,
            ClipsToBounds = true
        };

        // Sender name shown at the top of the bubble for group chats (first of a sender run).
        _senderNameLabel = new UILabel
        {
            Lines = 1,
            LineBreakMode = UILineBreakMode.TailTruncation,
            TranslatesAutoresizingMaskIntoConstraints = false,
            TextAlignment = UITextAlignment.Left
        };

        // add child views into hierarchical order
        _linkCard = new LinkPreviewCardView { Hidden = true };

        ContentView.AddSubviews(_avatarImageView, _bubbleView, _senderNameLabel, _messageLabel, _replyView, _replySenderTextLabel, _replyPreviewTextLabel, _linkCard, _timeLabel, _deliveryStateImageView, _reactionsStackView);

        // Layout-Constraints
        NSLayoutConstraint.ActivateConstraints(new[]
        {
            // Avatar
            _avatarImageView.LeadingAnchor.ConstraintEqualTo(ContentView.LeadingAnchor, 10),
            _avatarImageView.TopAnchor.ConstraintEqualTo(ContentView.TopAnchor, 10),
            _avatarImageView.WidthAnchor.ConstraintEqualTo(40),
            _avatarImageView.HeightAnchor.ConstraintEqualTo(40),

            // Chat bubble
            _bubbleView.LeadingAnchor.ConstraintEqualTo(_avatarImageView.TrailingAnchor, 10),
            _bubbleView.TrailingAnchor.ConstraintLessThanOrEqualTo(ContentView.TrailingAnchor, -50),
            _bubbleView.TopAnchor.ConstraintEqualTo(ContentView.TopAnchor, 10),
            _bubbleView.BottomAnchor.ConstraintEqualTo(_reactionsStackView.TopAnchor, -4),

            // Sender name at the top of the bubble (content tops retarget to it when shown)
            _senderNameLabel.TopAnchor.ConstraintEqualTo(_bubbleView.TopAnchor, 8),
            _senderNameLabel.LeadingAnchor.ConstraintEqualTo(_bubbleView.LeadingAnchor, 10),
            _senderNameLabel.TrailingAnchor.ConstraintEqualTo(_bubbleView.TrailingAnchor, -10),

            // Message reply view inside chat bubble (top managed dynamically for the sender name)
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

            // Message text inside chat bubble
            _messageLabelTopConstraint = _messageLabel.TopAnchor.ConstraintEqualTo(_replyView.BottomAnchor, 10),

            (_messageBottomToBubble = _messageLabel.BottomAnchor.ConstraintEqualTo(_bubbleView.BottomAnchor, -10)),
            _messageLabel.LeadingAnchor.ConstraintEqualTo(_bubbleView.LeadingAnchor, 10),
            _messageLabel.TrailingAnchor.ConstraintEqualTo(_bubbleView.TrailingAnchor, -10),

            // Link-preview card (leading/trailing fixed; bottom wiring toggled in Update)
            _linkCard.LeadingAnchor.ConstraintEqualTo(_bubbleView.LeadingAnchor, 10),
            _linkCard.TrailingAnchor.ConstraintEqualTo(_bubbleView.TrailingAnchor, -10),

            // Message Emoji-reactions
            _reactionsStackView.TopAnchor.ConstraintEqualTo(_bubbleView.BottomAnchor, 4),
            _reactionsStackView.TrailingAnchor.ConstraintEqualTo(_bubbleView.TrailingAnchor),
            _reactionsStackView.LeadingAnchor.ConstraintGreaterThanOrEqualTo(_bubbleView.LeadingAnchor),
            _reactionsStackView.WidthAnchor.ConstraintLessThanOrEqualTo(_bubbleView.WidthAnchor, 0.5f), // limit width to 50% of the chat bubble width

            // Message time stamp
            _timeLabel.TopAnchor.ConstraintEqualTo(_reactionsStackView.TopAnchor, 4),
            _timeLabel.LeadingAnchor.ConstraintEqualTo(_bubbleView.LeadingAnchor, 10),
            _timeLabel.BottomAnchor.ConstraintEqualTo(ContentView.BottomAnchor, -10),

            // Delivery state icon
            _deliveryStateImageView.CenterYAnchor.ConstraintEqualTo(_timeLabel.CenterYAnchor),
            _deliveryStateImageView.LeadingAnchor.ConstraintEqualTo(_timeLabel.TrailingAnchor, 8),
            _deliveryStateImageView.WidthAnchor.ConstraintEqualTo(16),
            _deliveryStateImageView.HeightAnchor.ConstraintEqualTo(16)
        });
        
        // Default reply top (no sender name) — retargeted in LayoutContentTop.
        _replyTopConstraint = _replyView.TopAnchor.ConstraintEqualTo(_bubbleView.TopAnchor, 10);
        _replyTopConstraint.Active = true;

        // Link-preview card bottom wiring — inactive until a preview is shown (see Update).
        _messageBottomToCard = _linkCard.TopAnchor.ConstraintEqualTo(_messageLabel.BottomAnchor, 8);
        _cardBottomToBubble = _linkCard.BottomAnchor.ConstraintEqualTo(_bubbleView.BottomAnchor, -10);
        _linkCard.Tapped = () =>
        {
            if (_message?.LinkPreview != null)
                _chatView?.NotifyLinkPreviewTapped(_message.LinkPreview);
        };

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

        ContentView.Transform = CoreGraphics.CGAffineTransform.MakeScale(1, -1);
    }

    // Pins the topmost bubble content (reply or message) to the sender name when shown,
    // otherwise to the bubble top.
    private void LayoutContentTop(bool showName, bool hasReply)
    {
        if (_replyTopConstraint != null) _replyTopConstraint.Active = false;
        _messageLabelTopConstraint.Active = false;

        var topAnchor = showName ? _senderNameLabel.BottomAnchor : _bubbleView.TopAnchor;
        var topPad = showName ? (nfloat)2 : (nfloat)10;

        if (hasReply)
        {
            _replyTopConstraint = _replyView.TopAnchor.ConstraintEqualTo(topAnchor, topPad);
            _replyTopConstraint.Active = true;
            _messageLabelTopConstraint = _messageLabel.TopAnchor.ConstraintEqualTo(_replyView.BottomAnchor, 10);
            _messageLabelTopConstraint.Active = true;
        }
        else
        {
            _messageLabelTopConstraint = _messageLabel.TopAnchor.ConstraintEqualTo(topAnchor, topPad);
            _messageLabelTopConstraint.Active = true;
        }
    }

    public void Update(int index, ChatMessage message, ChatView chatView, IMauiContext mauiContext)
    {
        if (chatView == null || message == null || mauiContext == null)
        {
            return;
        }

        _message = message;
        _chatView = chatView;

        try
        {
            _avatarImageView.AddWeakTapGestureRecognizerWithCommand(_message, _chatView.AvatarTappedCommand);
            _avatarImageView.UserInteractionEnabled = true;

            _bubbleView.AddWeakTapGestureRecognizerWithCommand(_message, _chatView.MessageTappedCommand);
            _bubbleView.UserInteractionEnabled = true;

            _reactionsStackView.AddWeakTapGestureRecognizerWithCommand(_message, _chatView.EmojiReactionTappedCommand);
            _reactionsStackView.UserInteractionEnabled = true;

            _bubbleView.BackgroundColor = chatView.OtherMessageBackgroundColor.ToPlatform();

            _messageLabel.SetMessage(
                message.TextContent,
                UIFont.SystemFontOfSize((nfloat)chatView.MessageFontSize),
                chatView.OtherMessageTextColor.ToPlatform(),
                chatView.LinkTextColor.ToPlatform(),
                chatView.DetectLinks);

            // Sender name (group chats): shown for the first message of a sender run.
            var chronoIndex = chatView.Messages.Count - 1 - index;
            var showName = chatView.ShowSenderName
                && !string.IsNullOrEmpty(message.SenderName)
                && MessageGrouping.IsFirstOfSenderRun(chatView.Messages, chronoIndex);

            _senderNameLabel.Hidden = !showName;
            if (showName)
            {
                _senderNameLabel.Text = message.SenderName;
                _senderNameLabel.TextColor = chatView.SenderNameTextColor.ToPlatform();
                _senderNameLabel.Font = UIFont.BoldSystemFontOfSize((nfloat)chatView.SenderNameFontSize);
            }
            else
            {
                _senderNameLabel.Text = null;
            }

            var hasReply = message.IsRepliedMessage && message.ReplyToMessage != null;
            if (hasReply)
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
            }
            else
            {
                _replyView.Hidden = true;
                _replySenderTextLabel.Hidden = true;
                _replyPreviewTextLabel.Hidden = true;
            }

            LayoutContentTop(showName, hasReply);

            // Link-preview card sits between the message text and the bubble bottom when present.
            if (chatView.EnableLinkPreview && message.LinkPreview != null)
            {
                _linkCard.Configure(message.LinkPreview, chatView);
                _linkCard.Hidden = false;
                _messageBottomToBubble.Active = false;
                _messageBottomToCard.Active = true;
                _cardBottomToBubble.Active = true;
            }
            else
            {
                _linkCard.Hidden = true;
                _messageBottomToCard.Active = false;
                _cardBottomToBubble.Active = false;
                _messageBottomToBubble.Active = true;
            }

            _timeLabel.Font = UIFont.SystemFontOfSize((nfloat)chatView.MessageTimeFontSize);
            _timeLabel.TextColor = chatView.MessageTimeTextColor.ToPlatform();
            _timeLabel.Text = message.Timestamp.ToString(chatView.MessageTimeFormat);

            _reactionsStackView.UpdateReactions(message.Reactions, chatView);

            if (message.SenderAvatar != null)
            {
                _avatarImageView.Image = UIImage.LoadFromData(NSData.FromArray(message.SenderAvatar));
            }
            else
            {
                if (string.IsNullOrEmpty(message.SenderInitials))
                {
                    _avatarImageView.Image = UIImageExtensions.CreateInitialsImage(message.SenderId.Trim()[..2].ToUpperInvariant(), 40f, 40f,
                        chatView.AvatarTextColor.ToPlatform(), chatView.AvatarBackgroundColor.ToCGColor());
                }
                else
                {
                    _avatarImageView.Image = UIImageExtensions.CreateInitialsImage(message.SenderInitials, 40f, 40f,
                        chatView.AvatarTextColor.ToPlatform(), chatView.AvatarBackgroundColor.ToCGColor());
                }
            }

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
            Console.WriteLine($"Error in {nameof(OtherTextMessageCell)}.{nameof(Update)}: {ex.Message}");
        }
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