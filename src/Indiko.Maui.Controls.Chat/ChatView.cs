using System.Windows.Input;
using Indiko.Maui.Controls.Chat.Models;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Indiko.Maui.Controls.Chat;
public class ChatView : View
{
    public static readonly BindableProperty ScrolledCommandProperty = BindableProperty.Create(nameof(ScrolledCommand), typeof(ICommand), typeof(ChatView), default(ICommand));
    public ICommand ScrolledCommand
    {
        get => (ICommand)GetValue(ScrolledCommandProperty);
        set => SetValue(ScrolledCommandProperty, value);
    }

    public static readonly BindableProperty MessageTappedCommandProperty = BindableProperty.Create(nameof(MessageTappedCommand), typeof(ICommand), typeof(ChatView), default(ICommand));
    public ICommand MessageTappedCommand
    {
        get => (ICommand)GetValue(MessageTappedCommandProperty);
        set => SetValue(MessageTappedCommandProperty, value);
    }


    public static readonly BindableProperty AvatarTappedCommandProperty = BindableProperty.Create(nameof(AvatarTappedCommand), typeof(ICommand), typeof(ChatView), default(ICommand));
    public ICommand AvatarTappedCommand
    {
        get => (ICommand)GetValue(AvatarTappedCommandProperty);
        set => SetValue(AvatarTappedCommandProperty, value);
    }

    public static readonly BindableProperty EmojiReactionTappedCommandProperty = BindableProperty.Create(nameof(EmojiReactionTappedCommand), typeof(ICommand), typeof(ChatView), default(ICommand));
    public ICommand EmojiReactionTappedCommand
    {
        get => (ICommand)GetValue(EmojiReactionTappedCommandProperty);
        set => SetValue(EmojiReactionTappedCommandProperty, value);
    }

    public static readonly BindableProperty LoadMoreMessagesCommandProperty = BindableProperty.Create(nameof(LoadMoreMessagesCommand), typeof(ICommand), typeof(ChatView), default(ICommand));
    public ICommand LoadMoreMessagesCommand
    {
        get => (ICommand)GetValue(LoadMoreMessagesCommandProperty);
        set => SetValue(LoadMoreMessagesCommandProperty, value);
    }


    public static readonly BindableProperty ScrolledToLastMessageCommandProperty = BindableProperty.Create(nameof(ScrolledToLastMessageCommand), typeof(ICommand), typeof(ChatView), default(ICommand));
    public ICommand ScrolledToLastMessageCommand
    {
        get => (ICommand)GetValue(ScrolledToLastMessageCommandProperty);
        set => SetValue(ScrolledToLastMessageCommandProperty, value);
    }

    public static readonly BindableProperty MessagesProperty = BindableProperty.Create(nameof(Messages), typeof(ObservableRangeCollection<ChatMessage>), typeof(ChatView), default(ObservableRangeCollection<ChatMessage>));

    public ObservableRangeCollection<ChatMessage> Messages
    {
        get => (ObservableRangeCollection<ChatMessage>)GetValue(MessagesProperty);
        set => SetValue(MessagesProperty, value);
    }


    public static readonly BindableProperty SystemMessageBackgroundColorProperty = BindableProperty.Create(nameof(SystemMessageBackgroundColor), typeof(Color), typeof(ChatView), Colors.LightYellow);
    public Color SystemMessageBackgroundColor
    {
        get => (Color)GetValue(SystemMessageBackgroundColorProperty);
        set => SetValue(SystemMessageBackgroundColorProperty, value);
    }

    public static readonly BindableProperty SystemMessageTextColorProperty = BindableProperty.Create(nameof(SystemMessageTextColor), typeof(Color), typeof(ChatView), Colors.Red);
    public Color SystemMessageTextColor
    {
        get => (Color)GetValue(SystemMessageTextColorProperty);
        set => SetValue(SystemMessageTextColorProperty, value);
    }

    public static readonly BindableProperty SystemMessageFontSizeProperty = BindableProperty.Create(nameof(SystemMessageFontSize), typeof(double), typeof(ChatView), 14d);
    public double SystemMessageFontSize
    {
        get => (double)GetValue(SystemMessageFontSizeProperty);
        set => SetValue(SystemMessageFontSizeProperty, value);
    }


    public static readonly BindableProperty OwnMessageBackgroundColorProperty = BindableProperty.Create(nameof(OwnMessageBackgroundColor), typeof(Color), typeof(ChatView), Colors.LightBlue);
    public Color OwnMessageBackgroundColor
    {
        get => (Color)GetValue(OwnMessageBackgroundColorProperty);
        set => SetValue(OwnMessageBackgroundColorProperty, value);
    }

    public static readonly BindableProperty OtherMessageBackgroundColorProperty = BindableProperty.Create(nameof(OtherMessageBackgroundColor), typeof(Color), typeof(ChatView), Colors.LightGray);
    public Color OtherMessageBackgroundColor
    {
        get => (Color)GetValue(OtherMessageBackgroundColorProperty);
        set => SetValue(OtherMessageBackgroundColorProperty, value);
    }

    public static readonly BindableProperty OwnMessageTextColorProperty = BindableProperty.Create(nameof(OwnMessageTextColor), typeof(Color), typeof(ChatView), Colors.Black);
    public Color OwnMessageTextColor
    {
        get => (Color)GetValue(OwnMessageTextColorProperty);
        set => SetValue(OwnMessageTextColorProperty, value);
    }

    public static readonly BindableProperty OtherMessageTextColorProperty = BindableProperty.Create(nameof(OtherMessageTextColor), typeof(Color), typeof(ChatView), Colors.Black);
    public Color OtherMessageTextColor
    {
        get => (Color)GetValue(OtherMessageTextColorProperty);
        set => SetValue(OtherMessageTextColorProperty, value);
    }

    public static readonly BindableProperty MessageFontSizeProperty = BindableProperty.Create(nameof(MessageFontSize), typeof(double), typeof(ChatView), 14d);
    public double MessageFontSize
    {
        get => (double)GetValue(MessageFontSizeProperty);
        set => SetValue(MessageFontSizeProperty, value);
    }

    public static readonly BindableProperty DateTextFontSizeProperty = BindableProperty.Create(nameof(DateTextFontSize), typeof(double), typeof(ChatView), 14d);
    public double DateTextFontSize
    {
        get => (double)GetValue(DateTextFontSizeProperty);
        set => SetValue(DateTextFontSizeProperty, value);
    }

    public static readonly BindableProperty DateTextColorProperty = BindableProperty.Create(nameof(DateTextColor), typeof(Color), typeof(ChatView), Colors.LightGray);
    public Color DateTextColor
    {
        get => (Color)GetValue(DateTextColorProperty);
        set => SetValue(DateTextColorProperty, value);
    }

    public static readonly BindableProperty MessageTimeFontSizeProperty = BindableProperty.Create(nameof(MessageTimeFontSize), typeof(double), typeof(ChatView), 12d);
    public double MessageTimeFontSize
    {
        get => (double)GetValue(MessageTimeFontSizeProperty);
        set => SetValue(MessageTimeFontSizeProperty, value);
    }

    public static readonly BindableProperty MessageTimeFormatProperty = BindableProperty.Create(nameof(MessageTimeFormat), typeof(string), typeof(ChatView), "HH:mm");
    public string MessageTimeFormat
    {
        get => (string)GetValue(MessageTimeFormatProperty);
        set => SetValue(MessageTimeFormatProperty, value);
    }

    public static readonly BindableProperty MessageTimeTextColorProperty = BindableProperty.Create(nameof(MessageTimeTextColor), typeof(Color), typeof(ChatView), Colors.LightGray);
    public Color MessageTimeTextColor
    {
        get => (Color)GetValue(MessageTimeTextColorProperty);
        set => SetValue(MessageTimeTextColorProperty, value);
    }

    public static readonly BindableProperty NewMessagesSeperatorTextProperty = BindableProperty.Create(nameof(NewMessagesSeperatorText), typeof(string), typeof(ChatView), "New Messages");
    public string NewMessagesSeperatorText
    {
        get => (string)GetValue(NewMessagesSeperatorTextProperty);
        set => SetValue(NewMessagesSeperatorTextProperty, value);
    }

    public static readonly BindableProperty NewMessagesSeperatorFontSizeProperty = BindableProperty.Create(nameof(NewMessagesSeperatorFontSize), typeof(double), typeof(ChatView), 14d);
    public double NewMessagesSeperatorFontSize
    {
        get => (double)GetValue(NewMessagesSeperatorFontSizeProperty);
        set => SetValue(NewMessagesSeperatorFontSizeProperty, value);
    }

    public static readonly BindableProperty NewMessagesSeperatorTextColorProperty = BindableProperty.Create(nameof(NewMessagesSeperatorTextColor), typeof(Color), typeof(ChatView), Colors.LightGray);
    public Color NewMessagesSeperatorTextColor
    {
        get => (Color)GetValue(NewMessagesSeperatorTextColorProperty);
        set => SetValue(NewMessagesSeperatorTextColorProperty, value);
    }

    public static readonly BindableProperty ShowNewMessagesSeperatorProperty = BindableProperty.Create(nameof(ShowNewMessagesSeperator), typeof(bool), typeof(ChatView), false);
    public bool ShowNewMessagesSeperator
    {
        get => (bool)GetValue(ShowNewMessagesSeperatorProperty);
        set => SetValue(ShowNewMessagesSeperatorProperty, value);
    }


    public static readonly BindableProperty EmojiReactionFontSizeProperty = BindableProperty.Create(nameof(EmojiReactionFontSize), typeof(double), typeof(ChatView), 10d);
    public double EmojiReactionFontSize
    {
        get => (double)GetValue(EmojiReactionFontSizeProperty);
        set => SetValue(EmojiReactionFontSizeProperty, value);
    }

    public static readonly BindableProperty EmojiReactionTextColorProperty = BindableProperty.Create(nameof(EmojiReactionTextColor), typeof(Color), typeof(ChatView), Colors.LightGray);
    public Color EmojiReactionTextColor
    {
        get => (Color)GetValue(EmojiReactionTextColorProperty);
        set => SetValue(EmojiReactionTextColorProperty, value);
    }

    public static readonly BindableProperty AvatarSizeProperty = BindableProperty.Create(nameof(AvatarSize), typeof(float), typeof(ChatView), 36f);
    public float AvatarSize
    {
        get => (float)GetValue(AvatarSizeProperty);
        set => SetValue(AvatarSizeProperty, value);
    }

    public static readonly BindableProperty AvatarBackgroundColorProperty = BindableProperty.Create(nameof(AvatarBackgroundColor), typeof(Color), typeof(ChatView), Colors.LightBlue);
    public Color AvatarBackgroundColor
    {
        get => (Color)GetValue(AvatarBackgroundColorProperty);
        set => SetValue(AvatarBackgroundColorProperty, value);
    }

    public static readonly BindableProperty AvatarTextColorProperty = BindableProperty.Create(nameof(AvatarTextColor), typeof(Color), typeof(ChatView), Colors.White);
    public Color AvatarTextColor
    {
        get => (Color)GetValue(AvatarTextColorProperty);
        set => SetValue(AvatarTextColorProperty, value);
    }

    public static readonly BindableProperty ScrollToFirstNewMessageProperty = BindableProperty.Create(nameof(ScrollToFirstNewMessage), typeof(bool), typeof(ChatView), true);
    public bool ScrollToFirstNewMessage
    {
        get => (bool)GetValue(ScrollToFirstNewMessageProperty);
        set => SetValue(ScrollToFirstNewMessageProperty, value);
    }

    public static readonly BindableProperty ScrollToLastMessageProperty = BindableProperty.Create(nameof(ScrollToLastMessage), typeof(bool), typeof(ChatView), true);
    public bool ScrollToLastMessage
    {
        get => (bool)GetValue(ScrollToLastMessageProperty);
        set => SetValue(ScrollToLastMessageProperty, value);
    }

    /// <summary>
    /// When true (default), tapping a video's play button opens it full screen. Set to false
    /// to play videos inline inside the chat bubble instead.
    /// </summary>
    public static readonly BindableProperty OpenVideoFullScreenProperty = BindableProperty.Create(nameof(OpenVideoFullScreen), typeof(bool), typeof(ChatView), true);
    public bool OpenVideoFullScreen
    {
        get => (bool)GetValue(OpenVideoFullScreenProperty);
        set => SetValue(OpenVideoFullScreenProperty, value);
    }

    /// <summary>
    /// When true (default), tapping an image opens a full-screen viewer with pinch-to-zoom and
    /// pan. <see cref="MessageTappedCommand"/> still fires. Set to false to handle taps yourself.
    /// </summary>
    public static readonly BindableProperty OpenImageFullScreenProperty = BindableProperty.Create(nameof(OpenImageFullScreen), typeof(bool), typeof(ChatView), true);
    public bool OpenImageFullScreen
    {
        get => (bool)GetValue(OpenImageFullScreenProperty);
        set => SetValue(OpenImageFullScreenProperty, value);
    }

    /// <summary>
    /// When true (default), the sender's <see cref="Models.ChatMessage.SenderName"/> is shown
    /// above incoming bubbles (de-duplicated for consecutive messages from the same sender).
    /// </summary>
    public static readonly BindableProperty ShowSenderNameProperty = BindableProperty.Create(nameof(ShowSenderName), typeof(bool), typeof(ChatView), true);
    public bool ShowSenderName
    {
        get => (bool)GetValue(ShowSenderNameProperty);
        set => SetValue(ShowSenderNameProperty, value);
    }

    public static readonly BindableProperty SenderNameTextColorProperty = BindableProperty.Create(nameof(SenderNameTextColor), typeof(Color), typeof(ChatView), Colors.MediumPurple);
    public Color SenderNameTextColor
    {
        get => (Color)GetValue(SenderNameTextColorProperty);
        set => SetValue(SenderNameTextColorProperty, value);
    }

    public static readonly BindableProperty SenderNameFontSizeProperty = BindableProperty.Create(nameof(SenderNameFontSize), typeof(double), typeof(ChatView), 12d);
    public double SenderNameFontSize
    {
        get => (double)GetValue(SenderNameFontSizeProperty);
        set => SetValue(SenderNameFontSizeProperty, value);
    }

    /// <summary>
    /// When true (default), URLs, phone numbers and email addresses inside text messages are
    /// detected and rendered as tappable links (opening the browser, dialer or mail app).
    /// </summary>
    public static readonly BindableProperty DetectLinksProperty = BindableProperty.Create(nameof(DetectLinks), typeof(bool), typeof(ChatView), true);
    public bool DetectLinks
    {
        get => (bool)GetValue(DetectLinksProperty);
        set => SetValue(DetectLinksProperty, value);
    }

    public static readonly BindableProperty LinkTextColorProperty = BindableProperty.Create(nameof(LinkTextColor), typeof(Color), typeof(ChatView), Colors.RoyalBlue);
    public Color LinkTextColor
    {
        get => (Color)GetValue(LinkTextColorProperty);
        set => SetValue(LinkTextColorProperty, value);
    }

    /// <summary>
    /// When true (default), swiping a message bubble to the right triggers a reply. The swipe
    /// raises the very same event as the context menu's "Reply" item: it invokes
    /// <see cref="LongPressedCommand"/> with a <see cref="Models.ContextAction"/> whose
    /// <c>Name</c> is <see cref="SwipeReplyActionName"/> ("reply" by default) and whose
    /// <c>Message</c> is the swiped <see cref="Models.ChatMessage"/>. Consumers therefore
    /// implement their reply logic in one place.
    /// </summary>
    public static readonly BindableProperty EnableSwipeToReplyProperty = BindableProperty.Create(nameof(EnableSwipeToReply), typeof(bool), typeof(ChatView), true);
    public bool EnableSwipeToReply
    {
        get => (bool)GetValue(EnableSwipeToReplyProperty);
        set => SetValue(EnableSwipeToReplyProperty, value);
    }

    /// <summary>
    /// The <see cref="Models.ContextAction.Name"/> raised through <see cref="LongPressedCommand"/>
    /// when a bubble is swiped to reply. Defaults to "reply" to match the default "Reply" context
    /// menu item's <c>Tag</c>; override it if you renamed that tag.
    /// </summary>
    public static readonly BindableProperty SwipeReplyActionNameProperty = BindableProperty.Create(nameof(SwipeReplyActionName), typeof(string), typeof(ChatView), "reply");
    public string SwipeReplyActionName
    {
        get => (string)GetValue(SwipeReplyActionNameProperty);
        set => SetValue(SwipeReplyActionNameProperty, value);
    }

    // ---- Scroll-to-bottom button (FAB) -------------------------------------------------------
    // A floating button that appears when the user scrolls away from the newest message; tapping
    // it jumps back to the bottom. An optional badge shows how many new messages arrived while the
    // user was scrolled up. Every aspect is styleable through the bindable properties below.

    /// <summary>
    /// When true (default), a floating "scroll to bottom" button is shown while the user is scrolled
    /// away from the newest message. Set false to disable the button entirely.
    /// </summary>
    public static readonly BindableProperty ShowScrollToBottomButtonProperty = BindableProperty.Create(nameof(ShowScrollToBottomButton), typeof(bool), typeof(ChatView), true);
    public bool ShowScrollToBottomButton
    {
        get => (bool)GetValue(ShowScrollToBottomButtonProperty);
        set => SetValue(ShowScrollToBottomButtonProperty, value);
    }

    /// <summary>Background (fill) color of the circular scroll-to-bottom button.</summary>
    public static readonly BindableProperty ScrollToBottomButtonBackgroundColorProperty = BindableProperty.Create(nameof(ScrollToBottomButtonBackgroundColor), typeof(Color), typeof(ChatView), Colors.White);
    public Color ScrollToBottomButtonBackgroundColor
    {
        get => (Color)GetValue(ScrollToBottomButtonBackgroundColorProperty);
        set => SetValue(ScrollToBottomButtonBackgroundColorProperty, value);
    }

    /// <summary>Color of the chevron icon drawn inside the scroll-to-bottom button.</summary>
    public static readonly BindableProperty ScrollToBottomButtonIconColorProperty = BindableProperty.Create(nameof(ScrollToBottomButtonIconColor), typeof(Color), typeof(ChatView), Colors.Black);
    public Color ScrollToBottomButtonIconColor
    {
        get => (Color)GetValue(ScrollToBottomButtonIconColorProperty);
        set => SetValue(ScrollToBottomButtonIconColorProperty, value);
    }

    /// <summary>Diameter (in device-independent units) of the scroll-to-bottom button.</summary>
    public static readonly BindableProperty ScrollToBottomButtonSizeProperty = BindableProperty.Create(nameof(ScrollToBottomButtonSize), typeof(double), typeof(ChatView), 44d);
    public double ScrollToBottomButtonSize
    {
        get => (double)GetValue(ScrollToBottomButtonSizeProperty);
        set => SetValue(ScrollToBottomButtonSizeProperty, value);
    }

    /// <summary>Spacing between the scroll-to-bottom button and the bottom/trailing edges of the chat.</summary>
    public static readonly BindableProperty ScrollToBottomButtonMarginProperty = BindableProperty.Create(nameof(ScrollToBottomButtonMargin), typeof(double), typeof(ChatView), 16d);
    public double ScrollToBottomButtonMargin
    {
        get => (double)GetValue(ScrollToBottomButtonMarginProperty);
        set => SetValue(ScrollToBottomButtonMarginProperty, value);
    }

    /// <summary>
    /// When true (default), an unread-count badge is shown on the scroll-to-bottom button counting
    /// messages that arrived while the user was scrolled up. Set false to hide the badge.
    /// </summary>
    public static readonly BindableProperty ShowScrollToBottomBadgeProperty = BindableProperty.Create(nameof(ShowScrollToBottomBadge), typeof(bool), typeof(ChatView), true);
    public bool ShowScrollToBottomBadge
    {
        get => (bool)GetValue(ShowScrollToBottomBadgeProperty);
        set => SetValue(ShowScrollToBottomBadgeProperty, value);
    }

    /// <summary>Background (fill) color of the unread-count badge.</summary>
    public static readonly BindableProperty ScrollToBottomBadgeBackgroundColorProperty = BindableProperty.Create(nameof(ScrollToBottomBadgeBackgroundColor), typeof(Color), typeof(ChatView), Colors.Red);
    public Color ScrollToBottomBadgeBackgroundColor
    {
        get => (Color)GetValue(ScrollToBottomBadgeBackgroundColorProperty);
        set => SetValue(ScrollToBottomBadgeBackgroundColorProperty, value);
    }

    /// <summary>Text color of the unread-count badge.</summary>
    public static readonly BindableProperty ScrollToBottomBadgeTextColorProperty = BindableProperty.Create(nameof(ScrollToBottomBadgeTextColor), typeof(Color), typeof(ChatView), Colors.White);
    public Color ScrollToBottomBadgeTextColor
    {
        get => (Color)GetValue(ScrollToBottomBadgeTextColorProperty);
        set => SetValue(ScrollToBottomBadgeTextColorProperty, value);
    }

    /// <summary>Font size of the unread-count badge text.</summary>
    public static readonly BindableProperty ScrollToBottomBadgeFontSizeProperty = BindableProperty.Create(nameof(ScrollToBottomBadgeFontSize), typeof(double), typeof(ChatView), 12d);
    public double ScrollToBottomBadgeFontSize
    {
        get => (double)GetValue(ScrollToBottomBadgeFontSizeProperty);
        set => SetValue(ScrollToBottomBadgeFontSizeProperty, value);
    }

    public static readonly BindableProperty MessageSpacingProperty = BindableProperty.Create(nameof(MessageSpacing), typeof(int), typeof(ChatView), 32);
    public int MessageSpacing
    {
        get => (int)GetValue(MessageSpacingProperty);
        set => SetValue(MessageSpacingProperty, value);
    }

    public static readonly BindableProperty SendIconProperty = BindableProperty.Create(nameof(SendIcon), typeof(ImageSource), typeof(ChatView));
    public ImageSource SendIcon
    {
        get => (ImageSource)GetValue(SendIconProperty);
        set => SetValue(SendIconProperty, value);
    }

    public static readonly BindableProperty ReadIconProperty = BindableProperty.Create(nameof(ReadIcon), typeof(ImageSource), typeof(ChatView));
    public ImageSource ReadIcon
    {
        get => (ImageSource)GetValue(ReadIconProperty);
        set => SetValue(ReadIconProperty, value);
    }

    public static readonly BindableProperty DeliveredIconProperty = BindableProperty.Create(nameof(DeliveredIcon), typeof(ImageSource), typeof(ChatView));
    public ImageSource DeliveredIcon
    {
        get => (ImageSource)GetValue(DeliveredIconProperty);
        set => SetValue(DeliveredIconProperty, value);
    }

    public static readonly BindableProperty ReplyMessageBackgroundColorProperty = BindableProperty.Create(nameof(ReplyMessageBackgroundColor), typeof(Color), typeof(ChatView), Colors.LightYellow);
    public Color ReplyMessageBackgroundColor
    {
        get => (Color)GetValue(ReplyMessageBackgroundColorProperty);
        set => SetValue(ReplyMessageBackgroundColorProperty, value);
    }

    public static readonly BindableProperty ReplyMessageTextColorProperty = BindableProperty.Create(nameof(ReplyMessageTextColor), typeof(Color), typeof(ChatView), Colors.Black);
    public Color ReplyMessageTextColor
    {
        get => (Color)GetValue(ReplyMessageTextColorProperty);
        set => SetValue(ReplyMessageTextColorProperty, value);
    }

    public static readonly BindableProperty ReplyMessageFontSizeProperty = BindableProperty.Create(nameof(ReplyMessageFontSize), typeof(double), typeof(ChatView), 10d);
    public double ReplyMessageFontSize
    {
        get => (double)GetValue(ReplyMessageFontSizeProperty);
        set => SetValue(ReplyMessageFontSizeProperty, value);
    }

    // ---- Tap reply-preview → jump to original -----------------------------------------------

    /// <summary>
    /// When true (default), tapping a message's reply preview scrolls the list to the original
    /// message it replies to (and briefly highlights it). Set false to keep the list still.
    /// </summary>
    public static readonly BindableProperty EnableJumpToRepliedMessageProperty = BindableProperty.Create(nameof(EnableJumpToRepliedMessage), typeof(bool), typeof(ChatView), true);
    public bool EnableJumpToRepliedMessage
    {
        get => (bool)GetValue(EnableJumpToRepliedMessageProperty);
        set => SetValue(EnableJumpToRepliedMessageProperty, value);
    }

    /// <summary>
    /// Raised when a reply preview is tapped, with the original <see cref="Models.ChatMessage"/> it
    /// refers to (resolved by <c>ReplyToMessage.MessageId</c>). Fires regardless of
    /// <see cref="EnableJumpToRepliedMessage"/> so consumers can react even when auto-jump is off.
    /// </summary>
    public static readonly BindableProperty RepliedMessageTappedCommandProperty = BindableProperty.Create(nameof(RepliedMessageTappedCommand), typeof(ICommand), typeof(ChatView), default(ICommand));
    public ICommand RepliedMessageTappedCommand
    {
        get => (ICommand)GetValue(RepliedMessageTappedCommandProperty);
        set => SetValue(RepliedMessageTappedCommandProperty, value);
    }

    /// <summary>
    /// Color flashed over the original message when the user jumps to it via a reply preview.
    /// Set to <see cref="Colors.Transparent"/> to disable the highlight.
    /// </summary>
    public static readonly BindableProperty RepliedMessageHighlightColorProperty = BindableProperty.Create(nameof(RepliedMessageHighlightColor), typeof(Color), typeof(ChatView), Color.FromRgba(255, 224, 130, 140));
    public Color RepliedMessageHighlightColor
    {
        get => (Color)GetValue(RepliedMessageHighlightColorProperty);
        set => SetValue(RepliedMessageHighlightColorProperty, value);
    }

    // Raised for the platform handler to perform the scroll + highlight. Internal so it stays an
    // implementation detail; consumers use RepliedMessageTappedCommand instead.
    internal event Action<ChatMessage> RepliedMessageJumpRequested;

    // Called by a message cell when its reply preview is tapped. Resolves the original message,
    // notifies the consumer command, and (when enabled) asks the handler to jump to it.
    internal void NotifyRepliedMessageTapped(string repliedMessageId)
    {
        if (string.IsNullOrEmpty(repliedMessageId) || Messages == null)
            return;

        var original = Messages.FirstOrDefault(m => m.MessageId == repliedMessageId);
        if (original == null)
            return;

        if (RepliedMessageTappedCommand?.CanExecute(original) == true)
            RepliedMessageTappedCommand.Execute(original);

        if (EnableJumpToRepliedMessage)
            RepliedMessageJumpRequested?.Invoke(original);
    }

    // ---- Link previews (URL unfurl cards) ---------------------------------------------------

    /// <summary>
    /// When true (default), a text message that carries a <see cref="Models.LinkPreview"/> renders
    /// an unfurl card (thumbnail + title + description + site) under its text. Set false to hide
    /// the card. The control never fetches anything — populate <c>ChatMessage.LinkPreview</c> in
    /// your app.
    /// </summary>
    public static readonly BindableProperty EnableLinkPreviewProperty = BindableProperty.Create(nameof(EnableLinkPreview), typeof(bool), typeof(ChatView), true);
    public bool EnableLinkPreview
    {
        get => (bool)GetValue(EnableLinkPreviewProperty);
        set => SetValue(EnableLinkPreviewProperty, value);
    }

    /// <summary>Background (fill) color of the link-preview card.</summary>
    public static readonly BindableProperty LinkPreviewBackgroundColorProperty = BindableProperty.Create(nameof(LinkPreviewBackgroundColor), typeof(Color), typeof(ChatView), Color.FromRgb(0xF2, 0xF2, 0xF2));
    public Color LinkPreviewBackgroundColor
    {
        get => (Color)GetValue(LinkPreviewBackgroundColorProperty);
        set => SetValue(LinkPreviewBackgroundColorProperty, value);
    }

    /// <summary>Color of the link-preview title text.</summary>
    public static readonly BindableProperty LinkPreviewTitleColorProperty = BindableProperty.Create(nameof(LinkPreviewTitleColor), typeof(Color), typeof(ChatView), Colors.Black);
    public Color LinkPreviewTitleColor
    {
        get => (Color)GetValue(LinkPreviewTitleColorProperty);
        set => SetValue(LinkPreviewTitleColorProperty, value);
    }

    /// <summary>Font size of the link-preview title text.</summary>
    public static readonly BindableProperty LinkPreviewTitleFontSizeProperty = BindableProperty.Create(nameof(LinkPreviewTitleFontSize), typeof(double), typeof(ChatView), 14d);
    public double LinkPreviewTitleFontSize
    {
        get => (double)GetValue(LinkPreviewTitleFontSizeProperty);
        set => SetValue(LinkPreviewTitleFontSizeProperty, value);
    }

    /// <summary>Color of the link-preview description text.</summary>
    public static readonly BindableProperty LinkPreviewDescriptionColorProperty = BindableProperty.Create(nameof(LinkPreviewDescriptionColor), typeof(Color), typeof(ChatView), Colors.Gray);
    public Color LinkPreviewDescriptionColor
    {
        get => (Color)GetValue(LinkPreviewDescriptionColorProperty);
        set => SetValue(LinkPreviewDescriptionColorProperty, value);
    }

    /// <summary>Font size of the link-preview description text.</summary>
    public static readonly BindableProperty LinkPreviewDescriptionFontSizeProperty = BindableProperty.Create(nameof(LinkPreviewDescriptionFontSize), typeof(double), typeof(ChatView), 12d);
    public double LinkPreviewDescriptionFontSize
    {
        get => (double)GetValue(LinkPreviewDescriptionFontSizeProperty);
        set => SetValue(LinkPreviewDescriptionFontSizeProperty, value);
    }

    /// <summary>Color of the link-preview site/domain label (shown above the title).</summary>
    public static readonly BindableProperty LinkPreviewSiteNameColorProperty = BindableProperty.Create(nameof(LinkPreviewSiteNameColor), typeof(Color), typeof(ChatView), Colors.RoyalBlue);
    public Color LinkPreviewSiteNameColor
    {
        get => (Color)GetValue(LinkPreviewSiteNameColorProperty);
        set => SetValue(LinkPreviewSiteNameColorProperty, value);
    }

    /// <summary>Font size of the link-preview site/domain label.</summary>
    public static readonly BindableProperty LinkPreviewSiteNameFontSizeProperty = BindableProperty.Create(nameof(LinkPreviewSiteNameFontSize), typeof(double), typeof(ChatView), 11d);
    public double LinkPreviewSiteNameFontSize
    {
        get => (double)GetValue(LinkPreviewSiteNameFontSizeProperty);
        set => SetValue(LinkPreviewSiteNameFontSizeProperty, value);
    }

    /// <summary>
    /// Optional command invoked when a link-preview card is tapped, with the tapped
    /// <see cref="Models.LinkPreview"/>. When not set, the card opens its <c>Url</c> in the default
    /// browser; set it to handle the tap yourself.
    /// </summary>
    public static readonly BindableProperty LinkPreviewTappedCommandProperty = BindableProperty.Create(nameof(LinkPreviewTappedCommand), typeof(ICommand), typeof(ChatView), default(ICommand));
    public ICommand LinkPreviewTappedCommand
    {
        get => (ICommand)GetValue(LinkPreviewTappedCommandProperty);
        set => SetValue(LinkPreviewTappedCommandProperty, value);
    }

    // Called by a text cell when its link-preview card is tapped. Runs the consumer command if set,
    // otherwise opens the URL in the default browser.
    internal void NotifyLinkPreviewTapped(LinkPreview preview)
    {
        if (preview == null)
            return;

        if (LinkPreviewTappedCommand != null)
        {
            if (LinkPreviewTappedCommand.CanExecute(preview))
                LinkPreviewTappedCommand.Execute(preview);
            return;
        }

        if (!string.IsNullOrWhiteSpace(preview.Url) && Uri.TryCreate(preview.Url, UriKind.Absolute, out var uri))
            _ = Microsoft.Maui.ApplicationModel.Launcher.Default.OpenAsync(uri);
    }

    public static readonly BindableProperty LongPressedCommandProperty =
    BindableProperty.Create(nameof(LongPressedCommand), typeof(ICommand), typeof(ChatView), default(ICommand));

    public ICommand LongPressedCommand
    {
        get => (ICommand)GetValue(LongPressedCommandProperty);
        set => SetValue(LongPressedCommandProperty, value);
    }

    public static readonly BindableProperty EmojiReactionsProperty = BindableProperty.Create(nameof(EmojiReactions), typeof(List<string>), typeof(ChatView), default(List<string>));
    public List<string> EmojiReactions
    {
        get => (List<string>)GetValue(EmojiReactionsProperty);
        set => SetValue(EmojiReactionsProperty, value);
    }

    public static readonly BindableProperty ContextMenuBackgroundColorProperty = BindableProperty.Create(nameof(ContextMenuBackgroundColor), typeof(Color), typeof(ChatView), Colors.White);
    public Color ContextMenuBackgroundColor
    {
        get => (Color)GetValue(ContextMenuBackgroundColorProperty);
        set => SetValue(ContextMenuBackgroundColorProperty, value);
    }

    public static readonly BindableProperty ContextMenuTextColorProperty = BindableProperty.Create(nameof(ContextMenuTextColor), typeof(Color), typeof(ChatView), Colors.Black);
    public Color ContextMenuTextColor
    {
        get => (Color)GetValue(ContextMenuTextColorProperty);
        set => SetValue(ContextMenuTextColorProperty, value);
    }


    public static readonly BindableProperty ContextMenuDestructiveTextColorProperty = BindableProperty.Create(nameof(ContextMenuDestructiveTextColor), typeof(Color), typeof(ChatView), Colors.Red);
    public Color ContextMenuDestructiveTextColor
    {
        get => (Color)GetValue(ContextMenuDestructiveTextColorProperty);
        set => SetValue(ContextMenuDestructiveTextColorProperty, value);
    }


    public static readonly BindableProperty ContextMenuDividerColorProperty = BindableProperty.Create(nameof(ContextMenuDividerColor), typeof(Color), typeof(ChatView), Colors.LightGray);
    public Color ContextMenuDividerColor
    {
        get => (Color)GetValue(ContextMenuDividerColorProperty);
        set => SetValue(ContextMenuDividerColorProperty, value);
    }

    public static readonly BindableProperty ContextMenuDividerHeightProperty = BindableProperty.Create(nameof(ContextMenuDividerHeight), typeof(int), typeof(ChatView), 1);
    public int ContextMenuDividerHeight
    {
        get => (int)GetValue(ContextMenuDividerHeightProperty);
        set => SetValue(ContextMenuDividerHeightProperty, value);
    }

    public static readonly BindableProperty ContextMenuFontSizeProperty = BindableProperty.Create(nameof(ContextMenuFontSize), typeof(double), typeof(ChatView), 14d);
    public double ContextMenuFontSize
    {
        get => (double)GetValue(ContextMenuFontSizeProperty);
        set => SetValue(ContextMenuFontSizeProperty, value);
    }

    public static readonly BindableProperty ContextMenuReactionFontSizeProperty = BindableProperty.Create(nameof(ContextMenuReactionFontSize), typeof(double), typeof(ChatView), 18d);
    public double ContextMenuReactionFontSize
    {
        get => (double)GetValue(ContextMenuReactionFontSizeProperty);
        set => SetValue(ContextMenuReactionFontSizeProperty, value);
    }

    public static readonly BindableProperty EnableContextMenuProperty = BindableProperty.Create(nameof(EnableContextMenu), typeof(bool), typeof(ChatView), true);
    public bool EnableContextMenu
    {
        get => (bool)GetValue(EnableContextMenuProperty);
        set => SetValue(EnableContextMenuProperty, value);
    }

    // bindable properties for list of ContextMenuItem
    public static readonly BindableProperty ContextMenuItemsProperty = BindableProperty.Create(nameof(ContextMenuItems), typeof(List<ContextMenuItem>), typeof(ChatView), default(List<ContextMenuItem>));
    public List<ContextMenuItem> ContextMenuItems
    {
        get => (List<ContextMenuItem>)GetValue(ContextMenuItemsProperty);
        set => SetValue(ContextMenuItemsProperty, value);
    }

    public ChatView()
    {
        EmojiReactions =
        [
            "😊",
            "❤️",
            "👍",
            "👎",
            "🔥",
            "👏",
            "😂",
            "😍",
            "😢",
            "😡",
            "🙌",
            "🤔",
            "🤣",
        ];

        ContextMenuItems =
        [
            new() { Name = "Copy", Tag = "copy" },
            new() { Name = "Reply", Tag = "reply" },
            new() { Name = "Delete", Tag = "delete", IsDestructive = true },
        ];
    }
}