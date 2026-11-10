
fixed-hash-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000764166:
  764166:	48 8b 85 58 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa8]
  76416d:	48 8b 50 08          	mov    rdx,QWORD PTR [rax+0x8]
  764171:	48 8b 85 50 ff ff ff 	mov    rax,QWORD PTR [rbp-0xb0]
  764178:	48 89 d6             	mov    rsi,rdx
  76417b:	48 89 c7             	mov    rdi,rax
  76417e:	e8 b1 b0 fe ff       	call   74f234
  764183:	85 c0                	test   eax,eax
  764185:	0f 94 c0             	sete   al
  764188:	84 c0                	test   al,al
  76418a:	74 0a                	je     764196
  76418c:	b8 00 00 00 00       	mov    eax,0x0
  764191:	e9 ae 0a 00 00       	jmp    764c44
