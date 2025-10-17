targetScope = 'local'
extension sayhello

param name string = 'John'

resource resHello 'SayHelloTo' = {
  name: name
}

output outputHello string = resHello.outputMessage // "Hello, John"
