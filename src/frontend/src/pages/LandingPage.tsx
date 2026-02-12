import React from 'react';

interface LandingPageProps {
  onStart: () => void;
  isLoading: boolean;
}

const LandingPage: React.FC<LandingPageProps> = ({ onStart, isLoading }) => {
  return (
    <div className="min-h-screen flex items-center justify-center bg-gradient-to-br from-slate-50 via-blue-50 to-cyan-50">
      <div className="max-w-2xl mx-auto px-6 text-center">
        {/* Icon */}
        <div className="w-20 h-20 mx-auto mb-8 rounded-2xl bg-gradient-to-br from-blue-600 to-cyan-500 flex items-center justify-center shadow-lg shadow-blue-200">
          <svg
            className="w-10 h-10 text-white"
            fill="none"
            stroke="currentColor"
            viewBox="0 0 24 24"
          >
            <path
              strokeLinecap="round"
              strokeLinejoin="round"
              strokeWidth={1.5}
              d="M9 12l2 2 4-4m5.618-4.016A11.955 11.955 0 0112 2.944a11.955 11.955 0 01-8.618 3.04A12.02 12.02 0 003 9c0 5.591 3.824 10.29 9 11.622 5.176-1.332 9-6.03 9-11.622 0-1.042-.133-2.052-.382-3.016z"
            />
          </svg>
        </div>

        {/* Heading */}
        <h1 className="text-4xl font-bold text-slate-900 mb-4 tracking-tight">
          AI Privacy Notice Copilot
        </h1>
        <p className="text-lg text-slate-600 mb-3 leading-relaxed">
          Create a GDPR-compliant privacy notice in minutes — no legal expertise needed.
        </p>
        <p className="text-base text-slate-500 mb-10 max-w-lg mx-auto">
          I'll guide you through a friendly conversation, explain everything in plain
          language, and generate a professional, ready-to-use privacy notice for your
          organisation.
        </p>

        {/* Features */}
        <div className="grid grid-cols-1 sm:grid-cols-3 gap-4 mb-10">
          {[
            {
              icon: '💬',
              title: 'Guided Questions',
              desc: 'Simple, one-at-a-time questions',
            },
            {
              icon: '📘',
              title: 'GDPR Explained',
              desc: 'Every field explained in plain English',
            },
            {
              icon: '📄',
              title: 'Ready-to-Use',
              desc: 'Copy or download your notice instantly',
            },
          ].map((f) => (
            <div
              key={f.title}
              className="bg-white/80 backdrop-blur rounded-xl p-4 border border-slate-200 shadow-sm"
            >
              <div className="text-2xl mb-2">{f.icon}</div>
              <h3 className="text-sm font-semibold text-slate-800 mb-1">{f.title}</h3>
              <p className="text-xs text-slate-500">{f.desc}</p>
            </div>
          ))}
        </div>

        {/* CTA */}
        <button
          onClick={onStart}
          disabled={isLoading}
          className="inline-flex items-center gap-2 bg-blue-600 hover:bg-blue-700 text-white font-semibold px-8 py-3.5 rounded-xl transition-all shadow-lg shadow-blue-200 hover:shadow-xl hover:shadow-blue-300 disabled:opacity-60 disabled:cursor-not-allowed"
        >
          {isLoading ? (
            <>
              <svg className="animate-spin h-5 w-5" viewBox="0 0 24 24">
                <circle
                  className="opacity-25"
                  cx="12"
                  cy="12"
                  r="10"
                  stroke="currentColor"
                  strokeWidth="4"
                  fill="none"
                />
                <path
                  className="opacity-75"
                  fill="currentColor"
                  d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z"
                />
              </svg>
              Starting...
            </>
          ) : (
            <>
              Start Building Your Privacy Notice
              <svg
                className="w-5 h-5"
                fill="none"
                stroke="currentColor"
                viewBox="0 0 24 24"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth={2}
                  d="M13 7l5 5m0 0l-5 5m5-5H6"
                />
              </svg>
            </>
          )}
        </button>

        <p className="text-xs text-slate-400 mt-6">
          Powered by Azure AI Foundry · GDPR Articles 13 &amp; 14 compliant
        </p>
      </div>
    </div>
  );
};

export default LandingPage;
