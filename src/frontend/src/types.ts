export interface StartChatResponse {
  sessionId: string;
  message: string;
}

export interface ChatMessageRequest {
  sessionId: string;
  userMessage: string;
}

export interface ChatMessageResponse {
  message: string;
  isNoticeReady: boolean;
  questionsAnswered: number;
  totalQuestions: number;
}

export interface GenerateNoticeRequest {
  sessionId: string;
}

export interface GenerateNoticeResponse {
  notice: string;
  format: string;
}

export interface ChatMessage {
  role: string;
  content: string;
  timestamp: string;
}

export interface ConversationHistoryResponse {
  sessionId: string;
  messages: ChatMessage[];
}
