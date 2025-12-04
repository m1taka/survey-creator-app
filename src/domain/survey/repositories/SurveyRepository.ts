// Domain Layer - Survey Repository Interface
import type { Survey } from '../entities/Survey'

export interface SurveyRepository {
  findAll(): Promise<Survey[]>
  findById(id: string): Promise<Survey | null>
  save(survey: Survey): Promise<Survey>
  update(id: string, survey: Survey): Promise<Survey>
  delete(id: string): Promise<void>
}
