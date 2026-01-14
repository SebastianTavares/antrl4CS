using Antlr4.Runtime;
using antrl4CS.Node;
using antrl4CS;   
using System;
using System.IO;

namespace antrl4CS
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            
            // 1. Leer input
            string inputText = "";
            string inputFile = "";
            string projDirectory = "";
            string choice = "";
            if (args.Length > 0 && File.Exists(args[0]))
            {
                inputText = File.ReadAllText(args[0]);
                projDirectory = Path.GetDirectoryName(args[0]);
            }
            else
            {
                Console.Write("Enter path of file (1) or code (2): ");
                choice = Console.ReadLine();
                if(choice.Trim() == "1")
                {
                    Console.WriteLine("Enter source:");
                    inputFile = Console.ReadLine();
                    projDirectory = Path.GetDirectoryName(inputFile);
                    inputText = File.ReadAllText(inputFile);
                }
                else if (choice == "2")
                {
                    Console.WriteLine("Enter source (end with Ctrl+Z):");
                    inputText = Console.In.ReadToEnd();
                    Console.WriteLine("Enter project's directory:");
                    projDirectory = Console.ReadLine();
                }
            }

            var projDeps = Directory.GetFiles(projDirectory, "*.txt", SearchOption.AllDirectories).Where(
                    f => !f.Contains(Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar)
                    && !f.Contains(Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar)
                    && !f.Contains(Path.DirectorySeparatorChar + "Legacy" + Path.DirectorySeparatorChar)
                    && !f.Equals(inputFile)).Select(f => File.ReadAllText(f)).ToList();

            // 2. Crear lexers y parsers
            var inputStream = new AntlrInputStream(inputText);
            var lexer = new construccion_semana2Lexer(inputStream);
            var tokens = new CommonTokenStream(lexer);
            var parser = new construccion_semana2Parser(tokens);

            var fileStreams = projDeps.Select(pd => new AntlrInputStream(pd)).ToList();
            var fileLexers = fileStreams.Select(fs => new construccion_semana2Lexer(fs)).ToList();
            var fileTokens = fileLexers.Select(fl => new CommonTokenStream(fl)).ToList();
            var fileParsers = fileTokens.Select(tk => new construccion_semana2Parser(tk)).ToList();

            var tree = parser.program();
            var fileTrees = fileParsers.Select(ps => ps.program()).ToList();

            // 3. Construir AST
            var visitor = new AstBuilderVisitor();
            var ast = visitor.VisitProgram(tree) as ProgramNode;
            var fileASTs = fileTrees.Select(t => visitor.VisitProgram(t) as ProgramNode).ToList();

            Console.WriteLine("ASTs construidos correctamente.");

            // 4. Ejecutar análisis semántico
            try
            {
                var analyzer = new SemanticAnalyzer();
                analyzer.Analyze(ast!, fileASTs);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n Análisis semántico completado sin errores.");
                Console.ResetColor();
            }
            catch (CompilerException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n SEMANTIC ERROR: {ex.Message}");
                Console.ResetColor();
                return;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine($"\n❌ INTERNAL ERROR: {ex}");
                Console.ResetColor();
                return;
            }

            // 5. Resumen
            Console.WriteLine("\n=== AST SUMMARY ===");
            Console.WriteLine($"Uses: {ast?.UseNodes.Count ?? 0}");
            foreach (var u in ast!.UseNodes)
                Console.WriteLine($" - use {u.ClassName}");

            Console.WriteLine($"Classes: {ast.ClassNodes.Count}");
            foreach (var c in ast.ClassNodes)
            {
                Console.WriteLine($" - class {c.Name}");
                foreach (var m in c.Members)
                {
                    switch (m)
                    {
                        case VariableDeclNode vd:
                            Console.WriteLine($"   declare {vd.Name}:{vd.Type?.BaseName ?? "?"}");
                            break;
                        case FunctionNode fn:
                            Console.WriteLine($"   {(fn.IsEntry ? "entry " : "")}func {fn.Name}(...):{fn.ReturnType.BaseName}");
                            break;
                        default:
                            Console.WriteLine($"   member: {m.GetType().Name}");
                            break;
                    }
                }
            }

            Console.WriteLine("\nProgram finished.");
        }
    }
}
