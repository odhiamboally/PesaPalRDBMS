// wwwroot/js/sql-editor.js
window.initializeSqlEditor = (element, dotNetHelper) => {
    if (!element) return;

    element.addEventListener('keydown', (e) => {
        // Check for Ctrl+Enter or Cmd+Enter (Mac)
        if (e.key === 'Enter' && (e.ctrlKey || e.metaKey)) {
            e.preventDefault(); // Stop a new line from being added
            dotNetHelper.invokeMethodAsync('ExecuteQueryFromJs');
        }
    });

    console.log('SQL editor ready with Ctrl+Enter support');
};