import { api } from "./client";
import type { FollowUpDto, MyAnswerSummary, PagedResult, QuestionDto, QuestionSort } from "../types";

export interface SubmitAnswerPayload {
  content: string;
  imageKey?: string;
  youtubeUrl?: string;
  referencedAnswerId: string | null;
}

export type OwnerQuestionAction = "hide" | "unhide";

// Mirrors QuestionsController (api/questions/*, api/users/{username}/questions, api/me/*).
export const questionsApi = {
  async submit(username: string, content: string, isAnonymous: boolean): Promise<void> {
    await api.post(`/users/${username}/questions`, { content, isAnonymous });
  },

  async getFeed(username: string, page: number, pageSize: number, sort: QuestionSort, search?: string): Promise<PagedResult<QuestionDto>> {
    const { data } = await api.get<PagedResult<QuestionDto>>(`/users/${username}/questions`, {
      params: { page, pageSize, sort, search: search || undefined },
    });
    return data;
  },

  async getById(id: string): Promise<QuestionDto> {
    const { data } = await api.get<QuestionDto>(`/questions/${id}`);
    return data;
  },

  async getMyQuestions(page: number, pageSize: number, sort: QuestionSort): Promise<PagedResult<QuestionDto>> {
    const { data } = await api.get<PagedResult<QuestionDto>>("/me/questions", { params: { page, pageSize, sort } });
    return data;
  },

  async getMyAnswers(search?: string): Promise<MyAnswerSummary[]> {
    const { data } = await api.get<MyAnswerSummary[]>("/me/answers", { params: { search: search || undefined } });
    return data;
  },

  async setHidden(id: string, action: OwnerQuestionAction): Promise<void> {
    await api.patch(`/questions/${id}/${action}`);
  },

  async remove(id: string): Promise<void> {
    await api.delete(`/questions/${id}`);
  },

  async answer(id: string, payload: SubmitAnswerPayload): Promise<void> {
    await api.post(`/questions/${id}/answer`, payload);
  },

  async uploadAnswerImage(file: File): Promise<string> {
    const form = new FormData();
    form.append("file", file);
    const { data } = await api.post<{ imageKey: string }>("/questions/answer-image", form, {
      headers: { "Content-Type": "multipart/form-data" },
    });
    return data.imageKey;
  },

  async submitFollowUp(id: string, content: string): Promise<FollowUpDto> {
    const { data } = await api.post<FollowUpDto>(`/questions/${id}/follow-up`, { content });
    return data;
  },
};
