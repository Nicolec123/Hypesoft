import { useDialog } from '@/components/ui/Dialog'
import { Button } from '@/components/ui/Button'

/**
 * Modal de confirmação para ações destrutivas (excluir produto/categoria).
 * Exibe mensagem e botões Cancelar/Confirmar. Ao confirmar, chama onConfirm e fecha o dialog.
 */
interface ConfirmDialogProps {
  title: string
  message: string
  onConfirm: () => void
  confirmLabel?: string
  cancelLabel?: string
  variant?: 'default' | 'destructive'
}

export function ConfirmDialog({
  title: _title,
  message,
  onConfirm,
  confirmLabel = 'Confirmar',
  cancelLabel = 'Cancelar',
  variant = 'destructive',
}: ConfirmDialogProps) {
  const ctx = useDialog()
  const close = () => ctx?.onOpenChange(false)

  const handleConfirm = () => {
    onConfirm()
    close()
  }

  return (
    <>
      <p className="mb-4">{message}</p>
      <div className="flex justify-end gap-2">
        <Button variant="outline" onClick={close}>
          {cancelLabel}
        </Button>
        <Button variant={variant} onClick={handleConfirm}>
          {confirmLabel}
        </Button>
      </div>
    </>
  )
}
