import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import LandingPage from '../pages/LandingPage';

describe('LandingPage', () => {
  it('renders the heading and CTA button', () => {
    render(<LandingPage onStart={() => {}} isLoading={false} />);

    expect(screen.getByText('AI Privacy Notice Copilot')).toBeInTheDocument();
    expect(
      screen.getByRole('button', { name: /start building/i })
    ).toBeInTheDocument();
  });

  it('renders the three feature cards', () => {
    render(<LandingPage onStart={() => {}} isLoading={false} />);

    expect(screen.getByText('Guided Questions')).toBeInTheDocument();
    expect(screen.getByText('GDPR Explained')).toBeInTheDocument();
    expect(screen.getByText('Ready-to-Use')).toBeInTheDocument();
  });

  it('calls onStart when CTA is clicked', async () => {
    const user = userEvent.setup();
    const onStart = vi.fn();
    render(<LandingPage onStart={onStart} isLoading={false} />);

    await user.click(screen.getByRole('button', { name: /start building/i }));
    expect(onStart).toHaveBeenCalledOnce();
  });

  it('shows loading state and disables button when isLoading=true', () => {
    render(<LandingPage onStart={() => {}} isLoading={true} />);

    const button = screen.getByRole('button', { name: /starting/i });
    expect(button).toBeDisabled();
  });

  it('mentions GDPR and Azure AI', () => {
    render(<LandingPage onStart={() => {}} isLoading={false} />);

    expect(screen.getByText(/gdpr-compliant/i)).toBeInTheDocument();
    expect(screen.getByText(/azure ai foundry/i)).toBeInTheDocument();
  });
});
