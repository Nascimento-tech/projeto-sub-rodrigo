CREATE TABLE IF NOT EXISTS Salas (
    Id TEXT PRIMARY KEY NOT NULL,
    Nome TEXT NOT NULL CHECK (length(trim(Nome)) > 0 AND length(Nome) <= 120),
    Andar INTEGER NOT NULL CHECK (Andar >= 0),
    QuantidadeAssentos INTEGER NOT NULL CHECK (QuantidadeAssentos > 0)
);

CREATE TABLE IF NOT EXISTS Reservas (
    Id TEXT PRIMARY KEY NOT NULL,
    SalaId TEXT NOT NULL,
    HorarioInicio TEXT NOT NULL,
    HorarioFim TEXT NOT NULL,
    CriadaEm TEXT NOT NULL,
    Cancelada INTEGER NOT NULL DEFAULT 0 CHECK (Cancelada IN (0, 1)),
    FOREIGN KEY (SalaId) REFERENCES Salas(Id) ON DELETE RESTRICT
);

CREATE INDEX IF NOT EXISTS IX_Reservas_SalaId_HorarioInicio_HorarioFim
    ON Reservas (SalaId, HorarioInicio, HorarioFim);
