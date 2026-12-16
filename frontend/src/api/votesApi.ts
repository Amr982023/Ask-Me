import { api } from "./client";

// Mirrors VotesController (api/questions/{id}/vote). Both calls return the new vote count.
export const votesApi = {
  async vote(questionId: string): Promise<number> {
    const { data } = await api.post<{ voteCount: number }>(`/questions/${questionId}/vote`);
    return data.voteCount;
  },

  async unvote(questionId: string): Promise<number> {
    const { data } = await api.delete<{ voteCount: number }>(`/questions/${questionId}/vote`);
    return data.voteCount;
  },
};
