
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000e63883:
  e63883:	55                   	push   rbp
  e63884:	48 89 e5             	mov    rbp,rsp
  e63887:	53                   	push   rbx
  e63888:	48 83 ec 48          	sub    rsp,0x48
  e6388c:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  e63890:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e63894:	48 89 c7             	mov    rdi,rax
  e63897:	e8 ce 19 fd ff       	call   e3526a
  e6389c:	89 45 cc             	mov    DWORD PTR [rbp-0x34],eax
  e6389f:	83 7d cc 00          	cmp    DWORD PTR [rbp-0x34],0x0
  e638a3:	7f 16                	jg     e638bb
  e638a5:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e638a9:	48 89 c7             	mov    rdi,rax
  e638ac:	e8 01 21 12 00       	call   f859b2
  e638b1:	b8 01 00 00 00       	mov    eax,0x1
  e638b6:	e9 2c 02 00 00       	jmp    e63ae7
  e638bb:	48 8b 05 06 ac 02 01 	mov    rax,QWORD PTR [rip+0x102ac06]        # 1e8e4c8
  e638c2:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  e638c9:	8b 55 cc             	mov    edx,DWORD PTR [rbp-0x34]
  e638cc:	89 d6                	mov    esi,edx
  e638ce:	48 89 c7             	mov    rdi,rax
  e638d1:	e8 66 16 67 ff       	call   4d4f3c
  e638d6:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  e638da:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  e638df:	75 16                	jne    e638f7
  e638e1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e638e5:	48 89 c7             	mov    rdi,rax
  e638e8:	e8 c5 20 12 00       	call   f859b2
  e638ed:	b8 01 00 00 00       	mov    eax,0x1
  e638f2:	e9 f0 01 00 00       	jmp    e63ae7
  e638f7:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e638fb:	48 89 c7             	mov    rdi,rax
  e638fe:	e8 f4 13 12 00       	call   f84cf7
  e63903:	83 e8 01             	sub    eax,0x1
  e63906:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  e63909:	83 7d d8 01          	cmp    DWORD PTR [rbp-0x28],0x1
  e6390d:	74 16                	je     e63925
  e6390f:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e63913:	48 89 c7             	mov    rdi,rax
  e63916:	e8 97 20 12 00       	call   f859b2
  e6391b:	b8 01 00 00 00       	mov    eax,0x1
  e63920:	e9 c2 01 00 00       	jmp    e63ae7
  e63925:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  e6392c:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e63930:	be 01 00 00 00       	mov    esi,0x1
  e63935:	48 89 c7             	mov    rdi,rax
  e63938:	e8 58 1b 12 00       	call   f85495
  e6393d:	85 c0                	test   eax,eax
  e6393f:	0f 95 c0             	setne  al
  e63942:	84 c0                	test   al,al
  e63944:	74 1a                	je     e63960
  e63946:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e6394a:	be 01 00 00 00       	mov    esi,0x1
  e6394f:	48 89 c7             	mov    rdi,rax
  e63952:	e8 43 1d 12 00       	call   f8569a
  e63957:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e6395b:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  e6395e:	eb 2e                	jmp    e6398e
  e63960:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e63964:	be 01 00 00 00       	mov    esi,0x1
  e63969:	48 89 c7             	mov    rdi,rax
  e6396c:	e8 89 1d 12 00       	call   f856fa
  e63971:	48 89 45 e8          	mov    QWORD PTR [rbp-0x18],rax
  e63975:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  e63979:	48 89 c6             	mov    rsi,rax
  e6397c:	48 8b 05 9d 9f 02 01 	mov    rax,QWORD PTR [rip+0x1029f9d]        # 1e8d920
  e63983:	48 89 c7             	mov    rdi,rax
  e63986:	e8 d1 18 b8 ff       	call   9e525c
  e6398b:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  e6398e:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  e63992:	7e 09                	jle    e6399d
  e63994:	81 7d dc ff ff 00 00 	cmp    DWORD PTR [rbp-0x24],0xffff
  e6399b:	7e 16                	jle    e639b3
  e6399d:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e639a1:	48 89 c7             	mov    rdi,rax
  e639a4:	e8 09 20 12 00       	call   f859b2
  e639a9:	b8 01 00 00 00       	mov    eax,0x1
  e639ae:	e9 34 01 00 00       	jmp    e63ae7
  e639b3:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e639b7:	8b 90 78 01 00 00    	mov    edx,DWORD PTR [rax+0x178]
  e639bd:	48 8b 05 04 ab 02 01 	mov    rax,QWORD PTR [rip+0x102ab04]        # 1e8e4c8
  e639c4:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e639cb:	89 d6                	mov    esi,edx
  e639cd:	48 89 c7             	mov    rdi,rax
  e639d0:	e8 59 7a 65 ff       	call   4bb42e
  e639d5:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  e639d9:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  e639de:	75 16                	jne    e639f6
  e639e0:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e639e4:	48 89 c7             	mov    rdi,rax
  e639e7:	e8 c6 1f 12 00       	call   f859b2
  e639ec:	b8 01 00 00 00       	mov    eax,0x1
  e639f1:	e9 f1 00 00 00       	jmp    e63ae7
  e639f6:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e639fa:	48 8d 90 d8 14 00 00 	lea    rdx,[rax+0x14d8]
  e63a01:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e63a04:	89 c6                	mov    esi,eax
  e63a06:	48 89 d7             	mov    rdi,rdx
  e63a09:	e8 e0 9b 70 ff       	call   56d5ee
  e63a0e:	85 c0                	test   eax,eax
  e63a10:	0f 94 c0             	sete   al
  e63a13:	84 c0                	test   al,al
  e63a15:	74 16                	je     e63a2d
  e63a17:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e63a1b:	48 89 c7             	mov    rdi,rax
  e63a1e:	e8 8f 1f 12 00       	call   f859b2
  e63a23:	b8 01 00 00 00       	mov    eax,0x1
  e63a28:	e9 ba 00 00 00       	jmp    e63ae7
  e63a2d:	48 8b 05 b4 72 02 01 	mov    rax,QWORD PTR [rip+0x10272b4]        # 1e8ace8
  e63a34:	c7 00 01 00 00 00    	mov    DWORD PTR [rax],0x1
  e63a3a:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e63a3e:	48 8d 98 d8 14 00 00 	lea    rbx,[rax+0x14d8]
  e63a45:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e63a48:	b9 01 00 00 00       	mov    ecx,0x1
  e63a4d:	ba 01 00 00 00       	mov    edx,0x1
  e63a52:	89 c6                	mov    esi,eax
  e63a54:	48 89 df             	mov    rdi,rbx
  e63a57:	e8 fe fe 84 ff       	call   6b395a
  e63a5c:	84 c0                	test   al,al
  e63a5e:	74 69                	je     e63ac9
  e63a60:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  e63a64:	48 8d 88 d8 14 00 00 	lea    rcx,[rax+0x14d8]
  e63a6b:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  e63a6e:	ba 00 00 00 00       	mov    edx,0x0
  e63a73:	89 c6                	mov    esi,eax
  e63a75:	48 89 cf             	mov    rdi,rcx
  e63a78:	e8 69 ea 68 ff       	call   4f24e6
  e63a7d:	89 c1                	mov    ecx,eax
  e63a7f:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  e63a83:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  e63a89:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  e63a8c:	89 c6                	mov    esi,eax
  e63a8e:	48 8b 05 53 8f 02 01 	mov    rax,QWORD PTR [rip+0x1028f53]        # 1e8c9e8
  e63a95:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  e63a9c:	e8 49 8c 7e ff       	call   64c6ea
  e63aa1:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e63aa5:	f2 0f 10 05 9b d5 6e 	movsd  xmm0,QWORD PTR [rip+0x6ed59b]        # 1551048
  e63aac:	00 
  e63aad:	48 89 c7             	mov    rdi,rax
  e63ab0:	e8 4f 1f 12 00       	call   f85a04
  e63ab5:	48 8b 05 2c 72 02 01 	mov    rax,QWORD PTR [rip+0x102722c]        # 1e8ace8
  e63abc:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  e63ac2:	b8 01 00 00 00       	mov    eax,0x1
  e63ac7:	eb 1e                	jmp    e63ae7
  e63ac9:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  e63acd:	48 89 c7             	mov    rdi,rax
  e63ad0:	e8 dd 1e 12 00       	call   f859b2
  e63ad5:	48 8b 05 0c 72 02 01 	mov    rax,QWORD PTR [rip+0x102720c]        # 1e8ace8
  e63adc:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  e63ae2:	b8 01 00 00 00       	mov    eax,0x1
  e63ae7:	48 83 c4 48          	add    rsp,0x48
  e63aeb:	5b                   	pop    rbx
  e63aec:	c9                   	leave
  e63aed:	c3                   	ret
