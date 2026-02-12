import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import ChatPage from '../pages/ChatPage';

// Mock the API module
vi.mock('../api', () => ({
  sendMessage: vi.fn().mockResolvedValue({
    message: 'Thanks! Now tell me about your data protection officer.',
    isNoticeReady: false,
    questionsAnswered: 1,
    totalQuestions: 13,
  }),
  generateNotice: vi.fn().mockResolvedValue({
    notice: '# Privacy Notice\n\n## 1. Who We Are\nTest Company',
    format: 'markdown',
  }),
}));

describe('ChatPage', () => {
  const defaultProps = {
    sessionId: 'test-session-123',
    initialMessage: 'Hello! I\'m your Privacy Notice Copilot. Let\'s get started!',
    onNoticeGenerated: vi.fn(),
  };

  it('renders the initial AI message', () => {
    render(<ChatPage {...defaultProps} />);

    // The initial message content should be rendered in a chat bubble
    expect(
      screen.getByText(/let's get started/i)
    ).toBeInTheDocument();
  });

  it('renders the header with title', () => {
    render(<ChatPage {...defaultProps} />);

    expect(
      screen.getByText('Privacy Notice Copilot')
    ).toBeInTheDocument();
    expect(
      screen.getByText(/gdpr articles 13/i)
    ).toBeInTheDocument();
  });

  it('renders the text input and send button', () => {
    render(<ChatPage {...defaultProps} />);

    expect(
      screen.getByPlaceholderText(/type your answer/i)
    ).toBeInTheDocument();
  });

  it('shows progress bar', () => {
    render(<ChatPage {...defaultProps} />);

    expect(screen.getByText(/progress/i)).toBeInTheDocument();
    expect(screen.getByText(/0 \/ 13/i)).toBeInTheDocument();
  });

  it('disables send button when input is empty', () => {
    render(<ChatPage {...defaultProps} />);

    const buttons = screen.getAllByRole('button');
    const sendButton = buttons[buttons.length - 1]; // Last button is send
    expect(sendButton).toBeDisabled();
  });

  it('allows typing in the input', async () => {
    const user = userEvent.setup();
    render(<ChatPage {...defaultProps} />);

    const input = screen.getByPlaceholderText(/type your answer/i);
    await user.type(input, 'ShopWell Ltd, London');

    expect(input).toHaveValue('ShopWell Ltd, London');
  });
});
