import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import ResultPage from '../pages/ResultPage';

describe('ResultPage', () => {
  const sampleNotice = `# Privacy Notice

**Last updated:** February 2026

## 1. Who We Are
ShopWell Ltd, 42 Green Lane, London EC2A 4PQ

## 2. Data Protection Officer
We do not have a dedicated DPO.

## 3. What Personal Data We Collect
Name, email, address, payment details.

## 4. How We Use Your Data
Order fulfilment, marketing, analytics.`;

  const defaultProps = {
    notice: sampleNotice,
    onStartOver: vi.fn(),
  };

  it('renders the privacy notice content', () => {
    render(<ResultPage {...defaultProps} />);

    expect(screen.getByText('Privacy Notice')).toBeInTheDocument();
    expect(screen.getByText(/shopwell ltd/i)).toBeInTheDocument();
  });

  it('renders copy and download buttons', () => {
    render(<ResultPage {...defaultProps} />);

    expect(screen.getByText('Copy')).toBeInTheDocument();
    expect(screen.getByText('Download .md')).toBeInTheDocument();
  });

  it('renders start over button', () => {
    render(<ResultPage {...defaultProps} />);

    expect(screen.getByText('Start Over')).toBeInTheDocument();
  });

  it('calls onStartOver when button is clicked', async () => {
    const user = userEvent.setup();
    const onStartOver = vi.fn();
    render(<ResultPage {...defaultProps} onStartOver={onStartOver} />);

    await user.click(screen.getByText('Start Over'));
    expect(onStartOver).toHaveBeenCalledOnce();
  });

  it('shows success header', () => {
    render(<ResultPage {...defaultProps} />);

    expect(screen.getByText('Your Privacy Notice')).toBeInTheDocument();
    expect(screen.getByText(/gdpr-compliant/i)).toBeInTheDocument();
  });
});
