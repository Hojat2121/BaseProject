// component-registry.ts
export const ComponentRegistry: { [key: string]: () => Promise<any> } = {
  'sub-system-form': () =>
    import('../../../features/security/subSystem/ui/sub-system-form/sub-system-form.component')
      .then(m => m.SubSystemFormComponent),

  'subSystem-list-shell': () =>
    import('../../../features/security/subSystem/ui/sub-system-list/sub-system-list.component')
      .then(m => m.SubSystemListComponent),
};
