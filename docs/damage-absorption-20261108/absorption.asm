  5cb8f1:	83 bd f4 fc ff ff 0b 	cmp    DWORD PTR [rbp-0x30c],0xb
  5cb8f8:	74 47                	je     5cb941
  5cb8fa:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb901:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb907:	be 9b 00 00 00       	mov    esi,0x9b
  5cb90c:	48 89 c7             	mov    rdi,rax
  5cb90f:	e8 26 8f f0 ff       	call   4d483a
  5cb914:	83 f8 06             	cmp    eax,0x6
  5cb917:	0f 94 c0             	sete   al
  5cb91a:	84 c0                	test   al,al
  5cb91c:	74 23                	je     5cb941
  5cb91e:	48 8b 85 e0 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x720]
  5cb925:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb92b:	be 94 00 00 00       	mov    esi,0x94
  5cb930:	48 89 c7             	mov    rdi,rax
  5cb933:	e8 02 8f f0 ff       	call   4d483a
  5cb938:	48 98                	cdqe
  5cb93a:	48 01 85 90 fd ff ff 	add    QWORD PTR [rbp-0x270],rax
  5cb941:	48 83 bd 90 fd ff ff 	cmp    QWORD PTR [rbp-0x270],0x1
  5cb948:	01 
  5cb949:	0f 8e a6 01 00 00    	jle    5cbaf5
  5cb94f:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb956:	0f b6 80 50 12 00 00 	movzx  eax,BYTE PTR [rax+0x1250]
  5cb95d:	84 c0                	test   al,al
  5cb95f:	0f 85 c1 00 00 00    	jne    5cba26
  5cb965:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb96c:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb972:	be 72 01 00 00       	mov    esi,0x172
  5cb977:	48 89 c7             	mov    rdi,rax
  5cb97a:	e8 bb 8e f0 ff       	call   4d483a
  5cb97f:	89 85 e0 fe ff ff    	mov    DWORD PTR [rbp-0x120],eax
  5cb985:	83 bd e0 fe ff ff 00 	cmp    DWORD PTR [rbp-0x120],0x0
  5cb98c:	0f 8e 63 01 00 00    	jle    5cbaf5
  5cb992:	8b 85 e0 fe ff ff    	mov    eax,DWORD PTR [rbp-0x120]
  5cb998:	48 98                	cdqe
  5cb99a:	48 8b 95 90 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x270]
  5cb9a1:	48 83 ea 01          	sub    rdx,0x1
  5cb9a5:	48 39 d0             	cmp    rax,rdx
  5cb9a8:	7f 38                	jg     5cb9e2
  5cb9aa:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cb9b1:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cb9b7:	b9 00 00 00 00       	mov    ecx,0x0
  5cb9bc:	ba 00 00 00 00       	mov    edx,0x0
  5cb9c1:	be 72 01 00 00       	mov    esi,0x172
  5cb9c6:	48 89 c7             	mov    rdi,rax
  5cb9c9:	e8 12 f2 03 00       	call   60abe0
  5cb9ce:	8b 85 e0 fe ff ff    	mov    eax,DWORD PTR [rbp-0x120]
  5cb9d4:	48 98                	cdqe
  5cb9d6:	48 29 85 90 fd ff ff 	sub    QWORD PTR [rbp-0x270],rax
  5cb9dd:	e9 13 01 00 00       	jmp    5cbaf5
  5cb9e2:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  5cb9e9:	ba 01 00 00 00       	mov    edx,0x1
  5cb9ee:	89 d3                	mov    ebx,edx
  5cb9f0:	29 c3                	sub    ebx,eax
  5cb9f2:	89 d8                	mov    eax,ebx
  5cb9f4:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5cb9fb:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5cba02:	b9 01 00 00 00       	mov    ecx,0x1
  5cba07:	89 c2                	mov    edx,eax
  5cba09:	be 72 01 00 00       	mov    esi,0x172
  5cba0e:	48 89 df             	mov    rdi,rbx
  5cba11:	e8 ca f1 03 00       	call   60abe0
  5cba16:	48 c7 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],0x1
  5cba1d:	01 00 00 00 
  5cba21:	e9 cf 00 00 00       	jmp    5cbaf5
  5cba26:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cba2d:	0f b6 80 50 12 00 00 	movzx  eax,BYTE PTR [rax+0x1250]
  5cba34:	3c 01                	cmp    al,0x1
  5cba36:	0f 85 b9 00 00 00    	jne    5cbaf5
  5cba3c:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cba43:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cba49:	be 73 01 00 00       	mov    esi,0x173
  5cba4e:	48 89 c7             	mov    rdi,rax
  5cba51:	e8 e4 8d f0 ff       	call   4d483a
  5cba56:	89 85 e4 fe ff ff    	mov    DWORD PTR [rbp-0x11c],eax
  5cba5c:	83 bd e4 fe ff ff 00 	cmp    DWORD PTR [rbp-0x11c],0x0
  5cba63:	0f 8e 8c 00 00 00    	jle    5cbaf5
  5cba69:	8b 85 e4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x11c]
  5cba6f:	48 98                	cdqe
  5cba71:	48 8b 95 90 fd ff ff 	mov    rdx,QWORD PTR [rbp-0x270]
  5cba78:	48 83 ea 01          	sub    rdx,0x1
  5cba7c:	48 39 d0             	cmp    rax,rdx
  5cba7f:	7f 35                	jg     5cbab6
  5cba81:	48 8b 85 f8 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x708]
  5cba88:	48 05 c0 01 00 00    	add    rax,0x1c0
  5cba8e:	b9 00 00 00 00       	mov    ecx,0x0
  5cba93:	ba 00 00 00 00       	mov    edx,0x0
  5cba98:	be 73 01 00 00       	mov    esi,0x173
  5cba9d:	48 89 c7             	mov    rdi,rax
  5cbaa0:	e8 3b f1 03 00       	call   60abe0
  5cbaa5:	8b 85 e4 fe ff ff    	mov    eax,DWORD PTR [rbp-0x11c]
  5cbaab:	48 98                	cdqe
  5cbaad:	48 29 85 90 fd ff ff 	sub    QWORD PTR [rbp-0x270],rax
  5cbab4:	eb 3f                	jmp    5cbaf5
  5cbab6:	48 8b 85 90 fd ff ff 	mov    rax,QWORD PTR [rbp-0x270]
  5cbabd:	ba 01 00 00 00       	mov    edx,0x1
  5cbac2:	89 d1                	mov    ecx,edx
  5cbac4:	29 c1                	sub    ecx,eax
  5cbac6:	89 c8                	mov    eax,ecx
  5cbac8:	48 8b 95 f8 f8 ff ff 	mov    rdx,QWORD PTR [rbp-0x708]
  5cbacf:	48 8d 9a c0 01 00 00 	lea    rbx,[rdx+0x1c0]
  5cbad6:	b9 01 00 00 00       	mov    ecx,0x1
  5cbadb:	89 c2                	mov    edx,eax
  5cbadd:	be 73 01 00 00       	mov    esi,0x173
  5cbae2:	48 89 df             	mov    rdi,rbx
  5cbae5:	e8 f6 f0 03 00       	call   60abe0
  5cbaea:	48 c7 85 90 fd ff ff 	mov    QWORD PTR [rbp-0x270],0x1
  5cbaf1:	01 00 00 00 
