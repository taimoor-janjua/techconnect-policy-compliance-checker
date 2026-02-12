import axios from 'axios';
import type {
  StartChatResponse,
  ChatMessageRequest,
  ChatMessageResponse,
  GenerateNoticeRequest,
  GenerateNoticeResponse,
} from './types';

const baseURL = import.meta.env.VITE_API_URL || '';

const client = axios.create({ baseURL });

export async function startChat(): Promise<StartChatResponse> {
  const { data } = await client.post<StartChatResponse>('/api/chat/start');
  return data;
}

export async function sendMessage(
  request: ChatMessageRequest
): Promise<ChatMessageResponse> {
  const { data } = await client.post<ChatMessageResponse>(
    '/api/chat/message',
    request
  );
  return data;
}

export async function generateNotice(
  request: GenerateNoticeRequest
): Promise<GenerateNoticeResponse> {
  const { data } = await client.post<GenerateNoticeResponse>(
    '/api/chat/generate',
    request
  );
  return data;
}
