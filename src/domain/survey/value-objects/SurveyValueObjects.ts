// Domain Layer - Value Objects
export class SurveyTitle {
  private constructor(private readonly value: string) {}

  static create(title: string): SurveyTitle {
    if (!title || title.trim().length === 0) {
      throw new Error('Survey title cannot be empty')
    }
    if (title.length > 200) {
      throw new Error('Survey title cannot exceed 200 characters')
    }
    return new SurveyTitle(title.trim())
  }

  getValue(): string {
    return this.value
  }
}

export class SurveyDescription {
  private constructor(private readonly value: string) {}

  static create(description: string): SurveyDescription {
    if (description.length > 1000) {
      throw new Error('Survey description cannot exceed 1000 characters')
    }
    return new SurveyDescription(description.trim())
  }

  getValue(): string {
    return this.value
  }
}
