import React from 'react';

interface ProgressBarProps {
  answered: number;
  total: number;
}

const ProgressBar: React.FC<ProgressBarProps> = ({ answered, total }) => {
  const pct = total > 0 ? Math.min((answered / total) * 100, 100) : 0;

  return (
    <div className="w-full">
      <div className="flex justify-between text-xs text-slate-500 mb-1">
        <span>Progress</span>
        <span>
          {answered} / {total} sections covered
        </span>
      </div>
      <div className="h-2 bg-slate-200 rounded-full overflow-hidden">
        <div
          className="h-full bg-gradient-to-r from-blue-500 to-cyan-400 rounded-full transition-all duration-500 ease-out"
          style={{ width: `${pct}%` }}
        />
      </div>
    </div>
  );
};

export default ProgressBar;
