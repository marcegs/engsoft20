import React from 'react';
import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  Button,
  Box,
  Select,
  MenuItem,
  FormControl,
  InputLabel,
} from '@mui/material';
import type { CreateTicketRequest, Category } from '../types';

interface TicketFormProps {
  open: boolean;
  categories: Category[];
  loading?: boolean;
  onSubmit: (data: CreateTicketRequest) => void;
  onClose: () => void;
}

export const TicketForm: React.FC<TicketFormProps> = ({ open, categories, loading, onSubmit, onClose }) => {
  const [formData, setFormData] = React.useState<CreateTicketRequest>({
    title: '',
    description: '',
    priority: 'Média',
    creatorId: 1, // TODO: Get from logged in user
    categoryId: 0,
  });

  const handleChange = (field: keyof CreateTicketRequest, value: any) => {
    setFormData((prev) => ({ ...prev, [field]: value }));
  };

  const handleSubmit = () => {
    if (formData.title && formData.description && formData.categoryId) {
      onSubmit(formData);
      setFormData({ title: '', description: '', priority: 'Média', creatorId: 1, categoryId: 0 });
    }
  };

  return (
    <Dialog open={open} onClose={onClose} maxWidth="sm" fullWidth>
      <DialogTitle>Novo Ticket</DialogTitle>
      <DialogContent dividers>
        <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 2 }}>
          <TextField
            label="Título"
            value={formData.title}
            onChange={(e) => handleChange('title', e.target.value)}
            fullWidth
            required
          />

          <TextField
            label="Descrição"
            value={formData.description}
            onChange={(e) => handleChange('description', e.target.value)}
            fullWidth
            multiline
            rows={4}
            required
          />

          <FormControl fullWidth required>
            <InputLabel>Categoria</InputLabel>
            <Select
              value={formData.categoryId}
              onChange={(e) => handleChange('categoryId', e.target.value)}
              label="Categoria"
            >
              <MenuItem value={0}>Selecionar categoria</MenuItem>
              {categories && Array.isArray(categories) && categories.map((cat) => (
                <MenuItem key={cat.id} value={cat.id}>
                  {cat.name}
                </MenuItem>
              ))}
            </Select>
          </FormControl>

          <FormControl fullWidth>
            <InputLabel>Prioridade</InputLabel>
            <Select
              value={formData.priority}
              onChange={(e) => handleChange('priority', e.target.value)}
              label="Prioridade"
            >
              <MenuItem value="Baixa">Baixa</MenuItem>
              <MenuItem value="Média">Média</MenuItem>
              <MenuItem value="Alta">Alta</MenuItem>
              <MenuItem value="Crítica">Crítica</MenuItem>
            </Select>
          </FormControl>
        </Box>
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>Cancelar</Button>
        <Button
          onClick={handleSubmit}
          variant="contained"
          disabled={!formData.title || !formData.description || !formData.categoryId || loading}
        >
          Criar
        </Button>
      </DialogActions>
    </Dialog>
  );
};
