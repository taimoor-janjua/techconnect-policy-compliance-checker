import { useState } from 'react';
import LandingPage from './pages/LandingPage';
import ChatPage from './pages/ChatPage';
import ResultPage from './pages/ResultPage';
import { startChat } from './api';

type AppView = 'landing' | 'chat' | 'result';

function App() {
  const [view, setView] = useState<AppView>('landing');
  const [sessionId, setSessionId] = useState('');
  const [initialMessage, setInitialMessage] = useState('');
  const [notice, setNotice] = useState('');
  const [isStarting, setIsStarting] = useState(false);

  const handleStart = async () => {
    setIsStarting(true);
    try {
      const response = await startChat();
      setSessionId(response.sessionId);
      setInitialMessage(response.message);
      setView('chat');
    } catch (err) {
      console.error('Failed to start chat:', err);
      alert('Failed to connect to the server. Please make sure the backend is running.');
    } finally {
      setIsStarting(false);
    }
  };

  const handleNoticeGenerated = (generatedNotice: string) => {
    setNotice(generatedNotice);
    setView('result');
  };

  const handleStartOver = () => {
    setSessionId('');
    setInitialMessage('');
    setNotice('');
    setView('landing');
  };

  switch (view) {
    case 'landing':
      return <LandingPage onStart={handleStart} isLoading={isStarting} />;
    case 'chat':
      return (
        <ChatPage
          sessionId={sessionId}
          initialMessage={initialMessage}
          onNoticeGenerated={handleNoticeGenerated}
        />
      );
    case 'result':
      return <ResultPage notice={notice} onStartOver={handleStartOver} />;
  }
}

export default App;
