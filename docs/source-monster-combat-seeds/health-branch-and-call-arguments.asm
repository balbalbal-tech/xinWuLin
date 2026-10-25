
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005ad711:
  5ad711:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad715:	8b 40 48             	mov    eax,DWORD PTR [rax+0x48]
  5ad718:	85 c0                	test   eax,eax
  5ad71a:	7e 5f                	jle    5ad77b
  5ad71c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad720:	8b 50 48             	mov    edx,DWORD PTR [rax+0x48]
  5ad723:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad727:	89 90 08 18 00 00    	mov    DWORD PTR [rax+0x1808],edx
  5ad72d:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad731:	8b 40 48             	mov    eax,DWORD PTR [rax+0x48]
  5ad734:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad738:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad73f:	b9 00 00 00 00       	mov    ecx,0x0
  5ad744:	89 c2                	mov    edx,eax
  5ad746:	be 01 00 00 00       	mov    esi,0x1
  5ad74b:	48 89 df             	mov    rdi,rbx
  5ad74e:	e8 8d d4 05 00       	call   60abe0
  5ad753:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  5ad757:	8b 40 48             	mov    eax,DWORD PTR [rax+0x48]
  5ad75a:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5ad75e:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5ad765:	b9 00 00 00 00       	mov    ecx,0x0
  5ad76a:	89 c2                	mov    edx,eax
  5ad76c:	be 02 00 00 00       	mov    esi,0x2
  5ad771:	48 89 df             	mov    rdi,rbx
  5ad774:	e8 67 d4 05 00       	call   60abe0
  5ad779:	eb 50                	jmp    5ad7cb
  5ad77b:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad77f:	c7 80 08 18 00 00 01 	mov    DWORD PTR [rax+0x1808],0x1
  5ad786:	00 00 00 
  5ad789:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad78d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ad793:	b9 00 00 00 00       	mov    ecx,0x0
  5ad798:	ba 01 00 00 00       	mov    edx,0x1
  5ad79d:	be 01 00 00 00       	mov    esi,0x1
  5ad7a2:	48 89 c7             	mov    rdi,rax
  5ad7a5:	e8 36 d4 05 00       	call   60abe0
  5ad7aa:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5ad7ae:	48 05 c0 01 00 00    	add    rax,0x1c0
  5ad7b4:	b9 00 00 00 00       	mov    ecx,0x0
  5ad7b9:	ba 01 00 00 00       	mov    edx,0x1
  5ad7be:	be 02 00 00 00       	mov    esi,0x2
  5ad7c3:	48 89 c7             	mov    rdi,rax
  5ad7c6:	e8 15 d4 05 00       	call   60abe0
