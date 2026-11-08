
verified-original-gs-derived.data:     file format binary


Disassembly of section .data:

000000000060c90c <.data+0x20c90c>:
  60c90c:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c910:	0f b6 40 36          	movzx  eax,BYTE PTR [rax+0x36]
  60c914:	84 c0                	test   al,al
  60c916:	74 6f                	je     0x60c987
  60c918:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c91c:	c6 40 36 00          	mov    BYTE PTR [rax+0x36],0x0
  60c920:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c924:	8b 70 38             	mov    esi,DWORD PTR [rax+0x38]
  60c927:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c92b:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  60c92e:	89 c1                	mov    ecx,eax
  60c930:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c934:	0f b6 40 34          	movzx  eax,BYTE PTR [rax+0x34]
  60c938:	0f be d0             	movsx  edx,al
  60c93b:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c93f:	48 8d 58 3c          	lea    rbx,[rax+0x3c]
  60c943:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  60c94a:	48 8b 80 90 0a 00 00 	mov    rax,QWORD PTR [rax+0xa90]
  60c951:	c7 44 24 10 00 00 00 	mov    DWORD PTR [rsp+0x10],0x0
  60c958:	00
  60c959:	48 c7 44 24 08 00 00 	mov    QWORD PTR [rsp+0x8],0x0
  60c960:	00 00
  60c962:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  60c969:	41 89 f1             	mov    r9d,esi
  60c96c:	41 89 c8             	mov    r8d,ecx
  60c96f:	89 d1                	mov    ecx,edx
  60c971:	48 89 da             	mov    rdx,rbx
  60c974:	48 89 c6             	mov    rsi,rax
  60c977:	48 8b 05 6a 00 88 01 	mov    rax,QWORD PTR [rip+0x188006a]        # 0x1e8c9e8
  60c97e:	48 8d 78 38          	lea    rdi,[rax+0x38]
  60c982:	e8 77 42 10 00       	call   0x710bfe
  60c987:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c98b:	48 89 c7             	mov    rdi,rax
  60c98e:	e8 79 59 ee ff       	call   0x4f230c
  60c993:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  60c997:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c99b:	48 89 c7             	mov    rdi,rax
  60c99e:	e8 a1 59 ee ff       	call   0x4f2344
  60c9a3:	48 83 7d d0 00       	cmp    QWORD PTR [rbp-0x30],0x0
  60c9a8:	74 17                	je     0x60c9c1
  60c9aa:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  60c9ae:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60c9b1:	48 83 c0 08          	add    rax,0x8
  60c9b5:	48 8b 00             	mov    rax,QWORD PTR [rax]
  60c9b8:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  60c9bc:	48 89 d7             	mov    rdi,rdx
  60c9bf:	ff d0                	call   rax
